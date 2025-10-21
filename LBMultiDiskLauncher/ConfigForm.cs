using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using Unbroken.LaunchBox.Plugins;
using Unbroken.LaunchBox.Plugins.Data;
using System.Runtime.InteropServices;

namespace LBMultiDiskLauncher
{
    public partial class ConfigForm : Form
    {
        Font BoldFont = new Font(DefaultFont, FontStyle.Bold);

        public bool TestRig = false;

        public ConfigForm(bool testing = false)
        {
            InitializeComponent();

            // Check if we're in debugging
            TestRig = testing;

            // Load settings
            XmlSerializer SettingsSerializer = new XmlSerializer(typeof(List<MultiDiskInfo>));

            try
            {
                // Attempt to parse XML settings file
                using var SettingsFileStream = new FileStream("LBMultiDisk.xml", FileMode.Open);
                SavedMDSettings = (List<MultiDiskInfo>?)SettingsSerializer.Deserialize(SettingsFileStream) ?? [];
                // Make a working copy
                foreach (MultiDiskInfo mi in SavedMDSettings)
                {
                    MDSettings.Add(mi.Clone());
                }
            }
            catch (Exception ex)
            {
                // Throw out any errors and act like no file exists.
                ex.ToString(); // Get rid of silly VS warning
            }

            // Populate the emulators list, either with fake data during debugging,
            // or real data when called from Launchbox.
            if (TestRig)
            {
                emus = new IEmulator[3];
                emus[0] = new DummyEmulator
                {
                    Title = "<< Unassigned Emulator >>",
                    ApplicationPath = "C:\\Emulators\\Quasi88.exe",
                    CommandLine = "-english"
                };
                emus[1] = new DummyEmulator
                {
                    Title = "Very long retroarch title field",
                    ApplicationPath = "C:\\Emulators\\Retroarch.exe"
                };
                emus[2] = new DummyEmulator
                {
                    Title = "AppleWin",
                    ApplicationPath = "C:\\Emulators\\AppleWin.exe",
                    CommandLine = "-fullscreen"
                };
            }
            else
            {
                IDataManager idm = Unbroken.LaunchBox.Plugins.PluginHelper.DataManager;
                emus = idm.GetAllEmulators();
                // Remove the unassigned emulators entry.
                
            }
            emus = Array.FindAll(emus, x => x.Title.Contains("Unassigned Emulator") != true);
        }

        private IEmulator SelectedEmu = new DummyEmulator();
        private IEmulator[] emus = [];

        // Set this true when altering the listview selection to avoid
        // triggering a dirty check
        private bool IgnoreChanges = false;

        // Tracks whether changes have been made
        public bool Dirty = false;

        // Per-emulator settings
        public List<MultiDiskInfo> MDSettings = [];
        // Last copy loaded from disk, for "reset form" button
        public List<MultiDiskInfo> SavedMDSettings = [];
        // Currently selected emulator
        private MultiDiskInfo SelectedMD = new MultiDiskInfo();

        // Dummy class for creating fake emulator data
        class DummyEmulator : IEmulator
        {
            private string apppath = "";
            public string ApplicationPath { get { return apppath; } set { apppath = value; } }
            private string cmdline = "";
            public string CommandLine { get { return cmdline; } set { cmdline = value; } }
            public string DefaultPlatform { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

            private string id = "";
            public string Id { get { return id; } set { id = value; } }

            private string title = "";
            public string Title { get { return title; } set { title = value; } }
            public bool NoQuotes { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool NoSpace { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool HideConsole { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool FileNameWithoutExtensionAndPath { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string AutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string PauseAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string ResumeAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string ResetAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string SaveStateAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string LoadStateAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string SwapDiscsAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public string ExitAutoHotkeyScript { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool AutoExtract { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool UseStartupScreen { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool HideAllNonExclusiveFullscreenWindows { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public int StartupLoadDelay { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool HideMouseCursorInGame { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool DisableShutdownScreen { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool AggressiveWindowHiding { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public bool EnableHardcoreAchievements { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

            public IEmulatorPlatform AddNewEmulatorPlatform()
            {
                throw new NotImplementedException();
            }

            public IEmulatorPlatform[] GetAllEmulatorPlatforms()
            {
                throw new NotImplementedException();
            }

            public bool TryRemoveEmulatorPlatform(IEmulatorPlatform emulatorPlatform)
            {
                throw new NotImplementedException();
            }
        }

        private void ConfigForm_Load(object sender, EventArgs e)
        {
            // Bail if there are no emulators set up in Launchbox
            if (emus.Length == 0)
            {
                MessageBox.Show("You don't seem to have any emulators defined. You'll need to add one first.", "No emulators defined", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            lbEmulators.Items.Clear();
            // Populate emulator list
            foreach (IEmulator emu in emus)
            {
                ListViewItem lv = new ListViewItem(emu.Title);
                MultiDiskInfo? MDItem = MDSettings.Find(x => x.Title == emu.Title);
                // If we have a config for this emulator, bold it
                if (MDItem != null && MDItem.Enabled == true)
                {
                    lv.Font = BoldFont;
                }
                lbEmulators.Items.Add(lv);
            }

            // Select the first emulator
            lbEmulators.Items[0].Selected = true;
            SelectedMD = GetMDSettings(emus[0].Title);
        }

        private MultiDiskInfo GetMDSettings(string title)
        {
            MultiDiskInfo? MDTemp = MDSettings.Find(x => x.Title == title);
            if (MDTemp == null)
            {
                // No config exists; make a new one
                MultiDiskInfo NewMD = new MultiDiskInfo();
                NewMD.Title = title;
                MDSettings.Add(NewMD);
                return NewMD;
            }
            else
            {
                return MDTemp;
            }
        }

        private void UpdateExample()
        {
            // Update the example command line field
            if (chkEnabled.Checked == false)
            {
                txtExample.Text = "";
                txtTapeExample.Text = "";
                return;
            }

            string SampleFile = "";

            List<string> SampleText = new List<string>();
            SampleText.Add("\"" + SelectedEmu.ApplicationPath + "\"");
            SampleText.Add(SelectedEmu.CommandLine);

            // What's our prefix situation?
            if (txtPrefix1.Text.Length > 0)
            {
                // We have at least one disk prefix
                SampleFile = "{0} \"D:\\PC88\\WerDragon (Disk {1}).d88\"";
                SampleText.Add(String.Format(SampleFile, txtPrefix1.Text, "A"));

                if (txtPrefix2.Text.Length > 0)
                {
                    // We have a second disk prefix
                    SampleText.Add(String.Format(SampleFile, txtPrefix2.Text, "B"));
                }
            }
            else
            {
                // We have no disk prefixes
                SampleFile = "\"D:\\PC88\\WerDragon (Disk {0}).d88\"";
                SampleText.Add(String.Format(SampleFile, "A"));
                SampleText.Add(String.Format(SampleFile, "B"));
            }

            txtExample.Text = String.Join(" ", SampleText.ToArray());

            // Do we have a tape prefix?
            if (txtTapeExt.Text.Length > 0)
            {
                // Yeah; generate an example

                string tapeext = txtTapeExt.Text;
                // If there are multiple tape extensions, use the first one.
                string[] splittapes = txtTapeExt.Text.Split(",");
                if (splittapes.Length > 0)
                {
                    tapeext = splittapes[0];
                }

                SampleFile = $"D:\\PC88\\Astalon.{tapeext.Replace(".", "")}";
                SampleText = new List<string>();
                SampleText.Add($"\"{SelectedEmu.ApplicationPath}\"");
                SampleText.Add(SelectedEmu.CommandLine);

                if (txtTapePrefix.Text.Length > 0)
                {
                    // We need a tape prefix
                    SampleText.Add($"{txtTapePrefix.Text} \"{SampleFile}\"");
                }
                else
                {
                    // We don't!
                    SampleText.Add($"\"{SampleFile}\"");
                }
                txtTapeExample.Text = String.Join(" ", SampleText.ToArray());
            }
            else
            {
                txtTapeExample.Text = "No tape extension/prefix configured.";
            }
        }


        private void lbEmulators_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            // Ignore deselections, we only care about selections.
            if (e.IsSelected == false) return;

            SelectedEmu = emus[lbEmulators.SelectedIndices[0]];
            txtExe.Text = SelectedEmu.ApplicationPath;
            txtCommandLine.Text = SelectedEmu.CommandLine;

            SelectedMD = GetMDSettings(SelectedEmu.Title);
            IgnoreChanges = true;
            chkEnabled.Checked = SelectedMD.Enabled;
            txtPrefix1.Text = SelectedMD.DiskPrefix1;
            txtPrefix2.Text = SelectedMD.DiskPrefix2;
            txtTapeExt.Text = SelectedMD.TapeExtension;
            txtTapePrefix.Text = SelectedMD.TapePrefix;
            IgnoreChanges = false;

            UpdateExample();
        }

        private DialogResult SaveChanges(bool verify = true)
        {
            if (Dirty == true)
            {
                DialogResult dr = verify == false ? DialogResult.Yes : MessageBox.Show("You have unsaved changes. Save them?", "Unsaved changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                {
                    // If we just mark dirty false and carry on it'll overwrite everything; done.
                    Dirty = false;
                    return DialogResult.Yes;
                }
                else if (dr == DialogResult.Cancel)
                {
                    // Abort
                    return DialogResult.Cancel;
                }
            }
            else
            {
                // If dirty == false then we don't need to do anything.
                return DialogResult.Yes;
            }

            // Copy contents of currently edited item to master array, write it out, and push any changes to LB
            IgnoreChanges = true;
            SelectedMD.Enabled = chkEnabled.Checked;
            SelectedMD.DiskPrefix1 = txtPrefix1.Text;
            SelectedMD.DiskPrefix2 = txtPrefix2.Text;
            SelectedMD.TapePrefix = txtTapePrefix.Text;
            SelectedMD.TapeExtension = txtTapeExt.Text;
            IgnoreChanges = false;

            int MDIndex = MDSettings.FindIndex(x => x.Title == SelectedMD.Title);
            if (MDIndex == -1)
            {
                MDSettings.Add(SelectedMD);
            }
            else
            {
                MDSettings[MDIndex] = SelectedMD;
            }

            ListViewItem? lv = lbEmulators.FindItemWithText(SelectedMD.Title);
            if (lv != null)
            {
                lv.Font = SelectedMD.Enabled ? BoldFont : DefaultFont;
            }

            MDSettings.RemoveAll(md =>
            {
                if (md.Enabled == false && md.DiskPrefix1 == "" && md.DiskPrefix2 == "" && md.TapeExtension == "" && md.TapePrefix == "")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            });

            XmlSerializer SettingsSerializer = new XmlSerializer(typeof(List<MultiDiskInfo>));
            StreamWriter SettingsWriter = new StreamWriter("LBMultiDisk.xml");
            SettingsSerializer.Serialize(SettingsWriter, MDSettings);
            SettingsWriter.Close();

            MarkClean();

            return (DialogResult.Yes);
        }

        private void txtExe_TextChanged(object sender, EventArgs e)
        {
            // Read-only field
        }

        private void txtCommandLine_TextChanged(object sender, EventArgs e)
        {
            // Read-only field
        }

        private void txtPrefix1_TextChanged(object sender, EventArgs e)
        {
            SelectedMD.DiskPrefix1 = txtPrefix1.Text;
            MarkDirty();
            UpdateExample();
        }

        private void txtPrefix2_TextChanged(object sender, EventArgs e)
        {
            SelectedMD.DiskPrefix2 = txtPrefix2.Text;
            MarkDirty();
            UpdateExample();
        }

        private void txtTapeExt_TextChanged(object sender, EventArgs e)
        {
            SelectedMD.TapeExtension = txtTapeExt.Text;
            MarkDirty();
            UpdateExample();
        }

        private void txtTapePrefix_TextChanged(object sender, EventArgs e)
        {
            SelectedMD.TapePrefix = txtTapePrefix.Text;
            MarkDirty();
            UpdateExample();
        }
        private void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            grpSettings.Enabled = chkEnabled.Checked;
            SelectedMD.Enabled = chkEnabled.Checked;
            lbEmulators.SelectedItems[0].Font = chkEnabled.Checked ? BoldFont : DefaultFont;
            MarkDirty();
            UpdateExample();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveChanges(false);
        }

        private void MarkDirty()
        {
            if (IgnoreChanges) return;
            this.Text = "Multi-Disk Launcher [unsaved]";
            btnSave.Enabled = true;
            Dirty = true;
        }

        private void MarkClean()
        {
            this.Text = "Multi-Disk Launcher";
            btnSave.Enabled = false;
            Dirty = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ConfigForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = SaveChanges();
            if (dr == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }
        }
    }
}