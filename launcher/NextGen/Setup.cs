using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

class Setup : Form
{
    LauncherConfig c = LauncherConfig.Load();

    TabControl tabs;
    TabPage general;
    int[,] keys = ControlConfig.Load();
        Button[,] keyButtons = new Button[2,24];
    int[,] gamepads = GamepadConfig.Load();
    ComboBox[,] padBoxes = new ComboBox[2,16];

    TextBox game, firmware, hdd;
    CheckBox fullscreen, sound, fps;
    ComboBox movie;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Setup());
    }

    public Setup()
    {
        Text = "Tekken Tag Tournament HD - Setup";
        ClientSize = new Size(760, 550);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        tabs = new TabControl();
        tabs.SetBounds(10,10,740,480);
        general = new TabPage("General");
        tabs.TabPages.Add(general);
        Controls.Add(tabs);

        game = AddPath("Game Folder (NPUB30590)", c.GamePath, 20, false);

        firmware = AddPath("Firmware (dev_flash)", c.FirmwarePath, 80, false);
        hdd = AddPath("PS3 HDD Folder (dev_hdd0)", c.HddPath, 140, false);

        game.TextChanged += delegate {
            try
            {
                var p = Directory.GetParent(game.Text.Trim());
                if (p != null && p.Parent != null &&
                    p.Name.Equals("game", StringComparison.OrdinalIgnoreCase))
                    hdd.Text = p.Parent.FullName;
            }
            catch { }
        };


        fullscreen = AddCheck("Fullscreen", c.Fullscreen, 20, 205);
        sound = AddCheck("Enable Sound", c.Sound, 220, 205);
        fps = AddCheck("Show FPS", c.ShowFPS, 420, 205);

        var label = new Label();
        label.Text = "Movie Aspect Ratio";
        label.SetBounds(20, 250, 180, 25);
        general.Controls.Add(label);

        movie = new ComboBox();
        movie.DropDownStyle = ComboBoxStyle.DropDownList;
        movie.Items.AddRange(new object[] {
            "Original (4:3)",
            "Stretch (16:9)",
            "Zoom (16:9)"
        });
        movie.SelectedIndex = c.MovieMode;
        movie.SetBounds(220, 245, 460, 30);
        general.Controls.Add(movie);

        var ffLabel = new Label();
        ffLabel.Text = "FFmpeg Runtime";
        ffLabel.Font = new Font(Font, FontStyle.Bold);
        ffLabel.SetBounds(20, 300, 660, 25);
        general.Controls.Add(ffLabel);

        var ffStatus = new Label();
        ffStatus.Text = FFmpegRuntime.IsReady(LauncherConfig.Root)
            ? "Status: Installed and verified"
            : "Status: Installation required";
        ffStatus.SetBounds(20, 330, 660, 25);
        general.Controls.Add(ffStatus);

        var ffProgress = new ProgressBar();
        ffProgress.SetBounds(20, 365, 660, 22);
        general.Controls.Add(ffProgress);

        var ffButton = new Button();
        ffButton.Text = "Download FFmpeg";
        ffButton.SetBounds(20, 400, 180, 35);
        general.Controls.Add(ffButton);

        ffButton.Click += delegate {
            ffButton.Enabled = false;
            ffStatus.Text = "Downloading and verifying...";

            var worker = new System.ComponentModel.BackgroundWorker();
            worker.WorkerReportsProgress = true;

            worker.DoWork += delegate {
                FFmpegInstaller.Install(
                    LauncherConfig.Root,
                    delegate(int p) {
                        worker.ReportProgress(p);
                    });
            };

            worker.ProgressChanged += delegate(object sender,
                System.ComponentModel.ProgressChangedEventArgs e) {
                ffProgress.Value = e.ProgressPercentage;
            };

            worker.RunWorkerCompleted += delegate(object sender,
                System.ComponentModel.RunWorkerCompletedEventArgs e) {
                ffButton.Enabled = true;

                if (e.Error != null)
                {
                    ffStatus.Text = "Status: Installation failed";
                    MessageBox.Show(e.Error.Message);
                }
                else
                {
                    ffStatus.Text = "Status: Installed and verified";
                    ffProgress.Value = 100;
                }
            };

            worker.RunWorkerAsync();
        };


        var save = new Button();
        save.Text = "Save Settings";
        save.SetBounds(440, 505, 150, 35);
        save.Click += delegate { SaveSettings(); };
        Controls.Add(save);

        var close = new Button();
        close.Text = "Exit";
        close.SetBounds(600, 505, 140, 35);
        close.Click += delegate { Close(); };
        Controls.Add(close);

        AddPlayerTab(0);
        AddPlayerTab(1);

        AddGamepadTab();
    }

    TextBox AddPath(string name, string value, int y, bool file)
    {
        var label = new Label();
        label.Text = name;
        label.SetBounds(20, y, 660, 20);
        general.Controls.Add(label);

        var box = new TextBox();
        box.Text = value;
        box.SetBounds(20, y + 22, 540, 25);
        general.Controls.Add(box);

        var browse = new Button();
        browse.Text = "Browse...";
        browse.SetBounds(570, y + 20, 110, 27);

        browse.Click += delegate {
            if (file)
            {
                using (var d = new OpenFileDialog())
                {
                    d.Filter = "ELF files (*.elf)|*.elf";
                    if (d.ShowDialog() == DialogResult.OK)
                        box.Text = d.FileName;
                }
            }
            else
            {
                using (var d = new FolderBrowserDialog())
                {
                    d.Description = name;
                    if (d.ShowDialog() == DialogResult.OK)
                        box.Text = d.SelectedPath;
                }
            }
        };

        general.Controls.Add(browse);
        return box;
    }

    CheckBox AddCheck(string name, bool value, int x, int y)
    {
        var box = new CheckBox();
        box.Text = name;
        box.Checked = value;
        box.SetBounds(x, y, 190, 25);
        general.Controls.Add(box);
        return box;
    }

    void AddGamepadTab()
    {
        var page = new TabPage("Gamepad");

        for(int p=0;p<2;p++)
        {
            int player=p;
            int x=20+p*350;

            var title=new Label();
            title.Text="Player "+(p+1)+" - XInput";
            title.SetBounds(x,8,320,22);
            page.Controls.Add(title);

            for(int i=0;i<16;i++)
            {
                int index=i;
                int y=35+i*23;

                var label=new Label();
                label.Text=GamepadConfig.Labels[i];
                label.SetBounds(x,y+3,105,22);
                page.Controls.Add(label);

                var combo=new ComboBox();
                combo.DropDownStyle=ComboBoxStyle.DropDownList;
                combo.SetBounds(x+110,y,215,23);
                combo.Items.AddRange(GamepadConfig.Actions);

                combo.SelectedIndex=Array.IndexOf(
                    GamepadConfig.Masks,gamepads[p,i]);

                padBoxes[p,i]=combo;

                combo.SelectedIndexChanged+=delegate {
                    if(combo.SelectedIndex>=0)
                        gamepads[player,index]=
                            GamepadConfig.Masks[
                                combo.SelectedIndex];
                };

                page.Controls.Add(combo);
            }

            var reset=new Button();
            reset.Text="Restore Defaults";
            reset.SetBounds(x,410,180,30);

            reset.Click+=delegate {
                for(int i=0;i<16;i++)
                    padBoxes[player,i].SelectedIndex=
                        Array.IndexOf(
                            GamepadConfig.Masks,1<<i);
            };

            page.Controls.Add(reset);
        }

        tabs.TabPages.Add(page);
    }

    void AddPlayerTab(int player)
    {
        var page = new TabPage("Player " + (player+1));

        for (int i=0;i<ControlConfig.Names.Length;i++)
        {
            int index = i;
            int x = i < 12 ? 20 : 370;
            int y = 20 + (i % 12) * 30;

            var label = new Label();
            label.Text = ControlConfig.Labels[i];
            label.SetBounds(x,y+5,165,25);
            page.Controls.Add(label);

            var button = new Button();
            button.SetBounds(x+170,y,140,27);
            button.Text = ControlConfig.KeyName(keys[player,i]);
            keyButtons[player,i] = button;

            button.Click += delegate {
                using (var dialog = new Form())
                {
                    dialog.Text = "Press a key";
                    dialog.ClientSize = new Size(320,100);
                    dialog.StartPosition =
                        FormStartPosition.CenterParent;
                    dialog.FormBorderStyle =
                        FormBorderStyle.FixedDialog;
                    dialog.KeyPreview = true;
                    dialog.MaximizeBox = false;
                    dialog.MinimizeBox = false;

                    var message = new Label();
                    message.Text =
                        "Press a key. Delete clears extra combos. Esc cancels.";
                    message.Dock = DockStyle.Fill;
                    message.TextAlign =
                        System.Drawing.ContentAlignment.MiddleCenter;
                    dialog.Controls.Add(message);

                    dialog.KeyDown += delegate(object sender,
                        KeyEventArgs e)
                    {
                        e.Handled = true;
                        e.SuppressKeyPress = true;

                        if (e.KeyCode != Keys.Escape)
                        {
                                int vk = (int)e.KeyCode;
    if (index >= 19 && e.KeyCode == Keys.Delete)
    {
        keys[player,index] = 0;
        button.Text = "None";
        dialog.Close();
        return;
    }

                            if (vk >= 1 && vk <= 254)
                            {
                                keys[player,index] = vk;
                                button.Text =
                                    ControlConfig.KeyName(vk);
                            }
                        }
                        dialog.Close();
                    };

                    dialog.ShowDialog(this);
                }
            };

            page.Controls.Add(button);
        }

        var reset = new Button();
        reset.Text = "Restore Defaults";
        reset.SetBounds(20,400,180,32);
        reset.Click += delegate {
            for (int i=0;i<ControlConfig.Names.Length;i++)
            {
                keys[player,i] =
                    ControlConfig.DefaultKey(player,i);
                keyButtons[player,i].Text =
                    ControlConfig.KeyName(keys[player,i]);
            }
        };

        page.Controls.Add(reset);
        tabs.TabPages.Add(page);
    }

    bool ValidateKeys()
    {
        var used =
            new System.Collections.Generic.Dictionary<int,string>();

        for (int p=0;p<2;p++)
            for (int i=0;i<ControlConfig.Names.Length;i++)
            {
                int key = keys[p,i]; if (key == 0) continue;
                string name = "P" + (p+1) + " " +
                    ControlConfig.Labels[i];

                if (used.ContainsKey(key))
                {
                    MessageBox.Show(
                        "Key conflict: " +
                        ControlConfig.KeyName(key) + "\r\n" +
                        used[key] + " / " + name,
                        "Controller Settings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                used[key] = name;
            }

        return true;
    }

    void SaveSettings()
    {
        try
        {
                        c.GamePath = LauncherConfig.ResolvePath(game.Text.Trim());
            c.ElfPath = Path.Combine(c.GamePath, @"USRDIR\EBOOT.elf");
            c.FirmwarePath = LauncherConfig.ResolvePath(firmware.Text.Trim());
            c.HddPath = LauncherConfig.ResolvePath(hdd.Text.Trim());

            GameMount.Ensure(c);


            if (!Directory.Exists(c.GamePath) ||
                !File.Exists(c.ElfPath) ||
                !Directory.Exists(c.FirmwarePath) ||
                !Directory.Exists(c.HddPath))
            {
                MessageBox.Show("Please select valid game and firmware paths.");
                return;
            }

            c.Fullscreen = fullscreen.Checked;
            c.Sound = sound.Checked;
            c.ShowFPS = fps.Checked;
            c.MovieMode = movie.SelectedIndex;
            if (!ValidateKeys()) return;

            c.Save();
            ControlConfig.Append(keys);
            GamepadConfig.Append(gamepads);

            MessageBox.Show("Settings saved successfully.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
