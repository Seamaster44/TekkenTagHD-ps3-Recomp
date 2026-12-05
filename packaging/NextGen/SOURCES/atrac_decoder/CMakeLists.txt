cmake_minimum_required(VERSION 3.16)
project(atrac_decoder LANGUAGES CXX)

file(GLOB AT3_SOURCES CONFIGURE_DEPENDS
    "${CMAKE_CURRENT_SOURCE_DIR}/*.cpp"
)

add_library(atrac_decoder SHARED ${AT3_SOURCES})

target_include_directories(atrac_decoder PRIVATE
    "${CMAKE_CURRENT_SOURCE_DIR}"
)

set_target_properties(atrac_decoder PROPERTIES
    WINDOWS_EXPORT_ALL_SYMBOLS ON
    OUTPUT_NAME "atrac_decoder"
)
