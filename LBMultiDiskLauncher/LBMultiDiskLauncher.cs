using System;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;
using Unbroken.LaunchBox.Plugins;
using Unbroken.LaunchBox.Plugins.Data;

namespace LBMultiDiskLauncher
{
    public class MultiDiskInfo
    {
        public string Title = "";
        public bool Enabled = false;
        public string DiskPrefix1 = "";
        public string DiskPrefix2 = "";
        public string TapePrefix = "";
        public string TapeExtension = "";

        public MultiDiskInfo Clone()
        {
            return (MultiDiskInfo)MemberwiseClone();
        }
    }

    public class LBMultiDiskLauncher : ISystemMenuItemPlugin
    {
        public LBMultiDiskLauncher()
        {
            
        }

        public string Caption => "Multi-Disk Launcher...";
        public Image IconImage => Image.FromStream(new MemoryStream(Properties.Resources.sdmIcon));
        public bool ShowInLaunchBox => true;
        public bool ShowInBigBox => false;
        public bool AllowInBigBoxWhenLocked => false;

        // This has to stay here so it can get set by the debugging harness
        public bool TestRig = false;

        public void OnSelected()
        {
            ConfigForm cf = new ConfigForm(TestRig);
            cf.ShowDialog();
        }
    }

    public class LBMultiDiskLauncherGameLaunching : IGameLaunchingPlugin
    {
        public List<MultiDiskInfo>? MDSettings;

        // Fields to store old values from app entry to restore later
        string? OldAppPath;
        string? OldCommandLine;

        public List<MultiDiskInfo> LoadMultiDiskSettings(bool testing = false)
        {
            // Load settings
            XmlSerializer SettingsSerializer = new XmlSerializer(typeof(List<MultiDiskInfo>));
            try
            {
                // Attempt to parse XML settings file
                using var SettingsFileStream = new FileStream("LBMultiDisk.xml", FileMode.Open);
                MDSettings = (List<MultiDiskInfo>?)SettingsSerializer.Deserialize(SettingsFileStream);
                if (MDSettings == null)
                {
                    // Didn't load anything; return an empty list.
                    return new List<MultiDiskInfo>();
                }
                else
                {
                    // Return the settings.
                    return MDSettings;
                }
            }
            catch (Exception ex)
            {
                // Throw out any errors and return an empty list.
                ex.ToString(); // Mute VS warning
                return new List<MultiDiskInfo>();
            }
        }

        public void OnAfterGameLaunched(IGame game, IAdditionalApplication app, IEmulator emulator)
        {
            // If there's anything stored in the Old* variables, then restore it
            if (OldAppPath != null)
            {
                game.ApplicationPath = OldAppPath;
                game.CommandLine = OldCommandLine;
            }
        }

        public void OnBeforeGameLaunching(IGame game, IAdditionalApplication app, IEmulator emulator)
        {
            // Load settings
            // I couldn't find any way to determine if the user has made a trip to
            // the config dialog, so we just do this on every run. The cost should be minimal.
            MDSettings = LoadMultiDiskSettings();

            // Look for this emulator in the settings array
            MultiDiskInfo? SelectedMD = MDSettings.Find(x => x.Title == emulator.Title);
            if (SelectedMD == null) return; // No settings exist for this one; bail.
            if (SelectedMD.Enabled == false) return; // Entry is disabled; bail.

            // Retain the current values to put back after the launch occurs
            OldAppPath = game.ApplicationPath;
            OldCommandLine = game.CommandLine;

            // First things first: are we looking for tapes?
            if (SelectedMD.TapeExtension != "")
            {
                // Yes, we are. Was a tape file passed?
                bool TapeExtFound = false;
                if (SelectedMD.TapeExtension.Split(",").Length > 0)
                {
                    foreach(string ext in SelectedMD.TapeExtension.Split(","))
                    {
                        if (game.ApplicationPath.Contains("." + ext.Replace(".", ""), StringComparison.InvariantCultureIgnoreCase))
                        {
                            TapeExtFound = true;
                        }
                    }
                } else
                {
                    if (game.ApplicationPath.Contains("." + SelectedMD.TapeExtension.Replace(".", ""), StringComparison.InvariantCultureIgnoreCase))
                    {
                        TapeExtFound = true;
                    }
                }
                if (TapeExtFound)
                {
                    // Yes, it was. Apply tape logic.
                    game.CommandLine = $"{emulator.CommandLine} {SelectedMD.TapePrefix} %romfile%";
                    return; // Bail so we don't apply the disk logic.
                }
            }

            // If we got this far, then either tape logic is not enabled or no tape was passed.
            // Now we apply disk logic.

            // Check to see if there's a second disk defined for this game.
            IAdditionalApplication? disk2 = null;
            IAdditionalApplication[] ia = game.GetAllAdditionalApplications();
            foreach (var a in ia)
            {
                if (a.Disc == 2)
                    disk2 = a;
            }

            // Did we find a second disk?
            if (disk2 != null)
            {
                // Yes, so we need to generate a two-disk command line.
                // Check if we're doing prefixes
                if (SelectedMD.DiskPrefix1 != "" && SelectedMD.DiskPrefix2 != "")
                {
                    // Yes, prefixes
                    game.CommandLine = $"{emulator.CommandLine} {SelectedMD.DiskPrefix1} %romfile% {SelectedMD.DiskPrefix2} \"{disk2.ApplicationPath}\"";
                }
                else
                {
                    // No, no prefixes, so just correct the disk order.
                    game.CommandLine = $"{emulator.CommandLine} %romfile% \"{disk2.ApplicationPath}\" ";
                }
            } else
            {
                // Looks like this is a single-disk game.
                // Are we using disk prefixes?
                if (SelectedMD.DiskPrefix1 != "")
                {
                    // Yes we are, so inject that to the command line.
                    game.CommandLine = $"{emulator.CommandLine} {SelectedMD.DiskPrefix1} %romfile%";
                }

                // If we aren't using disk prefixes, and it's a single-disk game, then... we're done :)
            }
        }

        public void OnGameExited()
        {
            return;
        }
    }
}
