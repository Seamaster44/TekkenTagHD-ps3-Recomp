/*
 * ps3recomp - FFmpeg, loaded at run time (see ffmpeg_runtime.h)
 */

#include "ffmpeg_runtime.h"
#include "../guest_struct.h"

#ifdef PS3RECOMP_FFMPEG_RUNTIME

#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
typedef HMODULE ff_lib;
static ff_lib ff_open(const char* p) { return LoadLibraryA(p); }
static void*  ff_sym(ff_lib l, const char* n) { return (void*)(uintptr_t)GetProcAddress(l, n); }
static void   ff_close(ff_lib l) { FreeLibrary(l); }
#else
#include <dlfcn.h>
typedef void* ff_lib;
static ff_lib ff_open(const char* p) { return dlopen(p, RTLD_NOW | RTLD_LOCAL); }
static void*  ff_sym(ff_lib l, const char* n) { return dlsym(l, n); }
static void   ff_close(ff_lib l) { dlclose(l); }
#endif

/* The major the headers describe, which is the only one whose structs we can
 * read: libavcodec.so.63 / avcodec-63.dll / libavcodec.63.dylib. */
#define FF_MAJ_C AV_STRINGIFY(LIBAVCODEC_VERSION_MAJOR)
#define FF_MAJ_U AV_STRINGIFY(LIBAVUTIL_VERSION_MAJOR)
#if defined(_WIN32)
#define FF_AVCODEC_NAME "avcodec-" FF_MAJ_C ".dll"
#define FF_AVUTIL_NAME  "avutil-" FF_MAJ_U ".dll"
#elif defined(__APPLE__)
#define FF_AVCODEC_NAME "libavcodec." FF_MAJ_C ".dylib"
#define FF_AVUTIL_NAME  "libavutil." FF_MAJ_U ".dylib"
#else
#define FF_AVCODEC_NAME "libavcodec.so." FF_MAJ_C
#define FF_AVUTIL_NAME  "libavutil.so." FF_MAJ_U
#endif

static PS3FFmpeg s_ff;
static int s_state;   /* 0 not tried, 1 loaded, -1 unavailable */

static const char* env_or(const char* name, const char* dflt)
{
    const char* v = getenv(name);
    return (v && *v) ? v : dflt;
}

static int ff_load(void)
{
    const char* off = getenv("PS3RECOMP_FFMPEG");
    if (off && strcmp(off, "0") == 0) {
        printf("[ffmpeg] disabled by PS3RECOMP_FFMPEG=0\n");
        return -1;
    }
    const char* util_path  = env_or("PS3RECOMP_FFMPEG_AVUTIL", FF_AVUTIL_NAME);
    const char* codec_path = env_or("PS3RECOMP_FFMPEG_AVCODEC", FF_AVCODEC_NAME);
    /* avutil first: avcodec depends on it, and on Windows the loader finds an
     * already-loaded avutil by name. */
    ff_lib util = ff_open(util_path);
    ff_lib codec = util ? ff_open(codec_path) : NULL;
    if (!util || !codec) {
        printf("[ffmpeg] %s not found; decoders stay callback-only\n",
               util ? codec_path : util_path);
        if (util) ff_close(util);
        return -1;
    }

    int missing = 0;
#define FF_RESOLVE(lib, fn) \
    do { *(void**)&s_ff.fn = ff_sym(lib, #fn); \
         if (!s_ff.fn) { printf("[ffmpeg] missing %s\n", #fn); missing = 1; } } while (0)
    FF_RESOLVE(codec, avcodec_version);
    FF_RESOLVE(codec, avcodec_find_decoder);
    FF_RESOLVE(codec, avcodec_alloc_context3);
    FF_RESOLVE(codec, avcodec_open2);
    FF_RESOLVE(codec, avcodec_free_context);
    FF_RESOLVE(codec, avcodec_send_packet);
    FF_RESOLVE(codec, avcodec_receive_frame);
    FF_RESOLVE(codec, avcodec_flush_buffers);
    FF_RESOLVE(codec, av_packet_alloc);
    FF_RESOLVE(codec, av_packet_free);
    FF_RESOLVE(util, avutil_version);
    FF_RESOLVE(util, av_frame_alloc);
    FF_RESOLVE(util, av_frame_free);
    FF_RESOLVE(util, av_frame_unref);
    FF_RESOLVE(util, av_log_set_level);
#undef FF_RESOLVE

    if (!missing && ((s_ff.avcodec_version() >> 16) != LIBAVCODEC_VERSION_MAJOR ||
                     (s_ff.avutil_version() >> 16) != LIBAVUTIL_VERSION_MAJOR)) {
        printf("[ffmpeg] library is avcodec %u / avutil %u, built for %d / %d; "
               "not used\n", s_ff.avcodec_version() >> 16,
               s_ff.avutil_version() >> 16,
               LIBAVCODEC_VERSION_MAJOR, LIBAVUTIL_VERSION_MAJOR);
        missing = 1;
    }
    if (missing) {
        memset(&s_ff, 0, sizeof(s_ff));
        ff_close(codec);
        ff_close(util);
        return -1;
    }
    s_ff.av_log_set_level(AV_LOG_ERROR);
    unsigned v = s_ff.avcodec_version();
    printf("[ffmpeg] libavcodec %u.%u.%u loaded\n", v >> 16, (v >> 8) & 0xFF, v & 0xFF);
    /* The libraries stay loaded for the life of the process. */
    return 1;
}

/* Load once, even when two codec modules open from different threads. */
#ifdef _WIN32
static INIT_ONCE s_once = INIT_ONCE_STATIC_INIT;
static BOOL CALLBACK ff_once(PINIT_ONCE o, PVOID p, PVOID* c)
{
    (void)o; (void)p; (void)c;
    s_state = ff_load();
    return TRUE;
}
#else
#include <pthread.h>
static pthread_once_t s_once = PTHREAD_ONCE_INIT;
static void ff_once(void) { s_state = ff_load(); }
#endif

const PS3FFmpeg* ps3_ffmpeg_get(void)
{
#ifdef _WIN32
    InitOnceExecuteOnce(&s_once, ff_once, NULL, NULL);
#else
    pthread_once(&s_once, ff_once);
#endif
    return s_state > 0 ? &s_ff : NULL;
}


#include <libavformat/avformat.h>


static uint8_t sail_host_yuv[3110400];

#ifdef _WIN32
static SRWLOCK sail_movie_lock = SRWLOCK_INIT;

void sail_movie_read_lock(void)
{
    AcquireSRWLockShared(&sail_movie_lock);
}

void sail_movie_read_unlock(void)
{
    ReleaseSRWLockShared(&sail_movie_lock);
}
#endif


const uint8_t* sail_movie_host_yuv(void)
{
    return sail_host_yuv;
}

static int sail_store_frame(uint32_t dst, const AVFrame* frame)
{
#ifdef _WIN32
    if (!dst || frame->format != AV_PIX_FMT_YUV420P ||
        frame->width != 1920 || frame->height != 1080)
        return -1;

    const size_t size = 3110400;
    if ((uint64_t)dst + size > 0x100000000ull)
        return -2;

    uintptr_t pos = (uintptr_t)vm_base + dst;
    uintptr_t end = pos + size;

    while (pos < end) {
        MEMORY_BASIC_INFORMATION m;
        if (!VirtualQuery((void*)pos, &m, sizeof(m)))
            return -3;

        if (m.State != MEM_COMMIT ||
            (m.Protect & PAGE_GUARD))
            return -4;

        DWORD prot = m.Protect & 0xff;
        if (prot != PAGE_READWRITE &&
            prot != PAGE_EXECUTE_READWRITE)
            return -5;

        uintptr_t next = (uintptr_t)m.BaseAddress + m.RegionSize;
        if (next <= pos) return -6;
        pos = next;
    }

    uint32_t out = dst;
    AcquireSRWLockExclusive(&sail_movie_lock);

    for (int plane = 0; plane < 3; plane++) {
        int w = plane ? 960 : 1920;
        int h = plane ? 540 : 1080;

        if (!frame->data[plane] ||
            frame->linesize[plane] < w) {
            ReleaseSRWLockExclusive(&sail_movie_lock);
            return -7;
        }

        for (int y = 0; y < h; y++) {
            vm_memcpy_to(out,
                frame->data[plane] + (size_t)y * frame->linesize[plane],
                w);
            memcpy(sail_host_yuv + (out - dst),
                frame->data[plane] + (size_t)y * frame->linesize[plane],
                w);
            out += w;
        }
    }

    ReleaseSRWLockExclusive(&sail_movie_lock);

    printf("[HOST YUV] Y=%u U=%u V=%u\n",
        sail_host_yuv[500000],
        sail_host_yuv[2173600],
        sail_host_yuv[2692000]);

    printf("[SAIL FRAME] COPIED: %u bytes -> %08X\n",
           out - dst, dst);

    return 0;
#else
    return -8;
#endif
}

#ifdef _WIN32
static volatile LONG sail_movie_cancel = 0;

extern void sail_audio_reset(void);
extern unsigned sail_audio_push(const float* pcm, unsigned frames);

static unsigned char* sail_extract_audio(const char* path, size_t* size)
{
    FILE* fp = fopen(path, "rb");
    if (!fp) return NULL;

    unsigned char sector[2048];
    unsigned char* data = NULL;
    size_t used = 0;
    size_t capacity = 0;

    *size = 0;

    while (fread(sector, 1, sizeof(sector), fp) == sizeof(sector)) {
        if (InterlockedCompareExchange(&sail_movie_cancel, 0, 0))
            goto fail;

        unsigned char* q = sector + 14;

        if (memcmp(q, "\x00\x00\x01\xBD", 4) != 0)
            continue;

        size_t end = 6 + ((unsigned)q[4] << 8) + q[5];
        size_t start = 13 + q[8];

        if (end > 2034 || start >= end)
            continue;

        size_t n = end - start;

        if (used + n > capacity) {
            size_t next = capacity ? capacity * 2 : 65536;
            while (next < used + n) next *= 2;

            unsigned char* tmp = realloc(data, next);
            if (!tmp) goto fail;

            data = tmp;
            capacity = next;
        }

        memcpy(data + used, q + start, n);
        used += n;
    }

    fclose(fp);

    if (!used || used % 864 != 0) {
        free(data);
        return NULL;
    }

    for (size_t i = 0; i < used; i += 864) {
        if (memcmp(data + i, "\x0F\xD0\x48\x6A", 4) != 0) {
            free(data);
            return NULL;
        }
    }

    *size = used;
    printf("[SAIL AUDIO] Extracted %zu frames, %zu bytes\n",
           used / 864, used);

    return data;

fail:
    fclose(fp);
    free(data);
    return NULL;
}

#endif

int ps3_ffmpeg_probe_movie(const char* path, uint32_t dst)

{
    const PS3FFmpeg* f = ps3_ffmpeg_get();
    if (!f) return -1;

    ff_lib lib = ff_open(env_or(
        "PS3RECOMP_FFMPEG_AVFORMAT",
        "avformat-" AV_STRINGIFY(LIBAVFORMAT_VERSION_MAJOR) ".dll"));

    if (!lib) return -2;

    unsigned (*version)(void);
    const AVInputFormat* (*find_input)(const char*);
    int (*open_input)(AVFormatContext**, const char*,
                      const AVInputFormat*, AVDictionary**);
    int (*stream_info)(AVFormatContext*, AVDictionary**);
    int (*read_frame)(AVFormatContext*, AVPacket*);
    void (*close_input)(AVFormatContext**);
    void (*packet_unref)(AVPacket*);
    int (*copy_params)(AVCodecContext*, const AVCodecParameters*);

    *(void**)&version = ff_sym(lib, "avformat_version");
    *(void**)&find_input = ff_sym(lib, "av_find_input_format");
    *(void**)&open_input = ff_sym(lib, "avformat_open_input");
    *(void**)&stream_info = ff_sym(lib, "avformat_find_stream_info");
    *(void**)&read_frame = ff_sym(lib, "av_read_frame");
    *(void**)&close_input = ff_sym(lib, "avformat_close_input");

    ff_lib codec_lib = ff_open(env_or(
        "PS3RECOMP_FFMPEG_AVCODEC", FF_AVCODEC_NAME));

    if (!codec_lib) {
        ff_close(lib);
        return -3;
    }

    *(void**)&packet_unref = ff_sym(codec_lib, "av_packet_unref");
    *(void**)&copy_params = ff_sym(codec_lib, "avcodec_parameters_to_context");

    AVFormatContext* ctx = NULL;
    AVCodecContext* dec = NULL;
    AVPacket* pkt = NULL;
    AVFrame* frame = NULL;
    int result = -4;

    if (!version || !find_input || !open_input ||
        !stream_info || !read_frame || !close_input ||
        !packet_unref || !copy_params)
        goto done;

    if ((version() >> 16) != LIBAVFORMAT_VERSION_MAJOR)
        goto done;

    const AVInputFormat* fmt = find_input("mpeg");
    if (!fmt || open_input(&ctx, path, fmt, NULL) < 0)
        goto done;

    if (stream_info(ctx, NULL) < 0)
        goto done;

    int video = -1;

    for (unsigned i = 0; i < ctx->nb_streams; i++) {
        AVCodecParameters* par = ctx->streams[i]->codecpar;
        if (par->codec_type != AVMEDIA_TYPE_VIDEO)
            continue;

        const AVCodec* codec = f->avcodec_find_decoder(par->codec_id);
        if (!codec) goto done;

        dec = f->avcodec_alloc_context3(codec);
        if (!dec) goto done;

        if (copy_params(dec, par) < 0 ||
            f->avcodec_open2(dec, codec, NULL) < 0)
            goto done;

        video = (int)i;
        printf("[SAIL VIDEO] Stream: %dx%d codec=%d\n",
               par->width, par->height, par->codec_id);
        break;
    }

    if (video < 0) goto done;

    pkt = f->av_packet_alloc();
    frame = f->av_frame_alloc();
    if (!pkt || !frame) goto done;

    int decoded_frames = 0;
#ifdef _WIN32
    ULONGLONG movie_start = GetTickCount64();
#endif

    for (;;) {
#ifdef _WIN32
        if (InterlockedCompareExchange(&sail_movie_cancel, 0, 0))
            break;
#endif

        if (read_frame(ctx, pkt) < 0) break;

        if (pkt->stream_index == video &&
            f->avcodec_send_packet(dec, pkt) >= 0) {

            if (f->avcodec_receive_frame(dec, frame) >= 0) {
                printf("[SAIL VIDEO] FIRST FRAME DECODED: %dx%d format=%d\n",
                       frame->width, frame->height, frame->format);


                ++decoded_frames;
#ifdef _WIN32
                ULONGLONG target = movie_start +
                    ((ULONGLONG)(decoded_frames - 1) * 1001) / 30;
                ULONGLONG now = GetTickCount64();
                if (target > now)
                    Sleep((DWORD)(target - now));
#endif
                result = sail_store_frame(dst, frame);
                printf("[SAIL FRAME] Store result: %d\n", result);
                if (result != 0) goto done;

            }
        }

        packet_unref(pkt);

    }

done:
    if (frame) f->av_frame_free(&frame);
    if (pkt) f->av_packet_free(&pkt);
    if (dec) f->avcodec_free_context(&dec);
    if (ctx && close_input) close_input(&ctx);

    ff_close(codec_lib);
    ff_close(lib);
    return result;
}


#ifdef _WIN32

static DWORD WINAPI sail_audio_worker(LPVOID arg)
{
    size_t size = 0;
    unsigned char* data = sail_extract_audio((const char*)arg, &size);
    if (!data) return 1;

    const PS3FFmpeg* f = ps3_ffmpeg_get();
    AVCodecContext* dec = NULL;
    AVFrame* frame = NULL;
    AVPacket* pkt = NULL;

    if (!f) goto cleanup;

    const AVCodec* codec = f->avcodec_find_decoder(AV_CODEC_ID_ATRAC3P);
    if (!codec) goto cleanup;

    dec = f->avcodec_alloc_context3(codec);
    if (!dec) goto cleanup;

    dec->sample_rate = 48000;
    dec->block_align = 856;
    dec->ch_layout = (AVChannelLayout)AV_CHANNEL_LAYOUT_STEREO;

    if (f->avcodec_open2(dec, codec, NULL) < 0)
        goto cleanup;

    frame = f->av_frame_alloc();
    pkt = f->av_packet_alloc();

    if (!frame || !pkt) goto cleanup;

    printf("[SAIL AUDIO] Decoder ready\n");

    for (size_t i = 0; i < size; i += 864) {
        if (InterlockedCompareExchange(&sail_movie_cancel, 0, 0))
            break;

        unsigned char packet_data[856 + AV_INPUT_BUFFER_PADDING_SIZE] = {0};
        memcpy(packet_data, data + i + 8, 856);

        pkt->data = packet_data;
        pkt->size = 856;

        int ret = f->avcodec_send_packet(dec, pkt);
        pkt->data = NULL;
        pkt->size = 0;

        if (ret < 0) { fprintf(stderr, "[SAIL AUDIO ERROR] send_packet ret=%d packet=%zu\n", ret, i / 864); break; }

        while (f->avcodec_receive_frame(dec, frame) >= 0) {
            if (frame->format != AV_SAMPLE_FMT_FLTP ||
                frame->ch_layout.nb_channels != 2 ||
                frame->nb_samples > 2048 ||
                frame->nb_samples <= 0) {
                fprintf(stderr,
                    "[SAIL AUDIO ERROR] format=%d channels=%d samples=%d\n",
                    frame->format, frame->ch_layout.nb_channels,
                    frame->nb_samples);
                goto cleanup;
            }

            float pcm[4096];
            const float* left = (const float*)frame->extended_data[0];
            const float* right = (const float*)frame->extended_data[1];

            for (int j = 0; j < frame->nb_samples; j++) {
                pcm[j * 2] = left[j];
                pcm[j * 2 + 1] = right[j];
            }

            unsigned sent = 0;
            while (sent < (unsigned)frame->nb_samples) {
                if (InterlockedCompareExchange(&sail_movie_cancel, 0, 0))
                    goto cleanup;

                sent += sail_audio_push(pcm + sent * 2,
                    (unsigned)frame->nb_samples - sent);

                if (sent < (unsigned)frame->nb_samples)
                    Sleep(2);
            }

            f->av_frame_unref(frame);
        }
    }

cleanup:
    if (pkt) f->av_packet_free(&pkt);
    if (frame) f->av_frame_free(&frame);
    if (dec) f->avcodec_free_context(&dec);
    free(data);

    fprintf(stderr, "[SAIL AUDIO] Worker finished normally\n");
    return 0;
}

static HANDLE sail_movie_thread = NULL;
static HANDLE sail_audio_thread = NULL;
static char sail_movie_path[4096];
static uint32_t sail_movie_dst;


static DWORD WINAPI sail_movie_worker(LPVOID arg)
{
    (void)arg;
    int result = ps3_ffmpeg_probe_movie(
        sail_movie_path, sail_movie_dst);
    printf("[SAIL THREAD] Finished: %d\n", result);
    return 0;
}
#endif


#ifdef _WIN32
void sail_movie_stop(void)
{
    InterlockedExchange(&sail_movie_cancel, 1);
    if (sail_audio_thread) {
        WaitForSingleObject(sail_audio_thread, INFINITE);
        CloseHandle(sail_audio_thread);
        sail_audio_thread = NULL;
    }
    sail_audio_reset();


    if (sail_movie_thread) {
        WaitForSingleObject(sail_movie_thread, INFINITE);
        CloseHandle(sail_movie_thread);
        sail_movie_thread = NULL;
    }
}

int sail_movie_start(const char* path, uint32_t dst)
{
    sail_movie_stop();

    if (!path || strlen(path) >= sizeof(sail_movie_path))
        return -1;

    if (!ps3_ffmpeg_get())
        return -2;

    strcpy(sail_movie_path, path);
    sail_movie_dst = dst;

    InterlockedExchange(&sail_movie_cancel, 0);

    sail_movie_thread = CreateThread(
        NULL, 0, sail_movie_worker, NULL, 0, NULL);

    if (!sail_movie_thread)
        return -3;


    sail_audio_thread = CreateThread(NULL, 0,
        sail_audio_worker, sail_movie_path, 0, NULL);

    if (!sail_audio_thread)
        printf("[SAIL AUDIO] Thread creation failed\n");
    else
        printf("[SAIL AUDIO] Thread started\n");

    printf("[SAIL THREAD] Started\n");
    return 0;
}
#endif

#else

/* ISO C forbids an empty translation unit. */
typedef int ps3_ffmpeg_runtime_disabled;

#endif /* PS3RECOMP_FFMPEG_RUNTIME */
