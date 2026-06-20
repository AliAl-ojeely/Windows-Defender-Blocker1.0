using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Security.Principal;
using Microsoft.Win32;

namespace WindowsDefenderBlocker_1._0
{
    public partial class Form1 : Form
    {
        private bool isDefenderEnabled = true;
        private ContextMenuStrip menuStrip;

        public Form1()
        {
            InitializeComponent();
            CreateMenu();

            this.btnEnableDefender.Click -= btnEnableDefender_Click;
            this.btnEnableDefender.Click += btnEnableDefender_Click;

            this.btnDisableDefender.Click -= btnDisableDefender_Click;
            this.btnDisableDefender.Click += btnDisableDefender_Click;

            this.btnOpenSecurityCenter.Click -= btnOpenSecurityCenter_Click;
            this.btnOpenSecurityCenter.Click += btnOpenSecurityCenter_Click;

            if (!IsAdministrator())
            {
                RestartAsAdmin();
                return;
            }

            Languages.LanguageChanged += (s, e) => ApplyLanguage();

            UpdatePicture(true);
            ApplyLanguage();
            CheckTamperStatus();
        }

        // ------------------------------------------------------------------
        //  Admin elevation helpers
        // ------------------------------------------------------------------
        private bool IsAdministrator()
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private void RestartAsAdmin()
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                Verb = "runas",
                UseShellExecute = true
            };
            try
            {
                Process.Start(psi);
            }
            catch
            {
                MessageBox.Show("This app requires administrator privileges.", "Elevation Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Environment.Exit(0);
        }

        // ------------------------------------------------------------------
        //  UI helpers
        // ------------------------------------------------------------------
        private void SetButtonsEnabled(bool enabled)
        {
            btnEnableDefender.Enabled = enabled;
            btnDisableDefender.Enabled = enabled;
        }

        private void UpdatePicture(bool enabled)
        {
            isDefenderEnabled = enabled;
            try
            {
                if (enabled)
                    pictureBox1.Image = Properties.Resources.Enabled;
                else
                    pictureBox1.Image = Properties.Resources.Disabled;
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void UpdateStatus(string key, Color? color = null)
        {
            groupBox2.Text = Languages.GetString(key);
            if (color.HasValue)
                groupBox2.ForeColor = color.Value;
        }

        private void ApplyLanguage()
        {
            btnEnableDefender.Text = Languages.GetString("btnEnableDefender");
            btnDisableDefender.Text = Languages.GetString("btnDisableDefender");
            btnOpenSecurityCenter.Text = Languages.GetString("btnOpenSecurityCenter");
            btnMenu.Text = Languages.GetString("btnMenu");
            groupBox2.Text = Languages.GetString("groupBox2");

            if (menuStrip != null)
            {
                foreach (ToolStripMenuItem item in menuStrip.Items)
                {
                    if (item.Name == "menuOpenSecurity")
                        item.Text = Languages.GetString("menuOpenSecurity");
                    else if (item.Name == "menuLanguages")
                        item.Text = Languages.GetString("menuLanguages");
                    else if (item.Name == "menuAbout")
                        item.Text = Languages.GetString("menuAbout");
                    if (item.Name == "menuLanguages" && item.HasDropDownItems)
                    {
                        foreach (ToolStripMenuItem sub in item.DropDownItems)
                        {
                            if (sub.Name == "menuLanguageEnglish")
                                sub.Text = Languages.GetString("menuLanguageEnglish");
                            else if (sub.Name == "menuLanguageArabic")
                                sub.Text = Languages.GetString("menuLanguageArabic");
                            else if (sub.Name == "menuLanguageRussian")
                                sub.Text = Languages.GetString("menuLanguageRussian");
                            else if (sub.Name == "menuLanguageFrench")
                                sub.Text = Languages.GetString("menuLanguageFrench");
                        }
                    }
                }
            }

            CheckTamperStatus();
        }

        // ------------------------------------------------------------------
        //  Create the Menu dropdown
        // ------------------------------------------------------------------
        private void CreateMenu()
        {
            menuStrip = new ContextMenuStrip();

            ToolStripMenuItem menuOpenSecurity = new ToolStripMenuItem
            {
                Name = "menuOpenSecurity",
                Text = "Open Windows Security Settings"
            };
            menuOpenSecurity.Click += (s, e) => OpenWindowsSecurityHome();
            menuStrip.Items.Add(menuOpenSecurity);

            ToolStripMenuItem menuLanguages = new ToolStripMenuItem
            {
                Name = "menuLanguages",
                Text = "Languages"
            };
            ToolStripMenuItem langEnglish = new ToolStripMenuItem { Name = "menuLanguageEnglish", Text = "English" };
            langEnglish.Click += (s, e) => { Languages.Current = Language.English; };

            ToolStripMenuItem langArabic = new ToolStripMenuItem { Name = "menuLanguageArabic", Text = "Arabic" };
            langArabic.Click += (s, e) => { Languages.Current = Language.Arabic; };

            ToolStripMenuItem langRussian = new ToolStripMenuItem { Name = "menuLanguageRussian", Text = "Russian" };
            langRussian.Click += (s, e) => { Languages.Current = Language.Russian; };

            ToolStripMenuItem langFrench = new ToolStripMenuItem { Name = "menuLanguageFrench", Text = "French" };
            langFrench.Click += (s, e) => { Languages.Current = Language.French; };

            menuLanguages.DropDownItems.AddRange(new ToolStripItem[] { langEnglish, langArabic, langRussian, langFrench });
            menuStrip.Items.Add(menuLanguages);

            // About
            ToolStripMenuItem menuAbout = new ToolStripMenuItem
            {
                Name = "menuAbout",
                Text = "About"
            };
            menuAbout.Click += (s, e) =>
            {
                using (frmAbout about = new frmAbout())
                {
                    about.ShowDialog(this);
                }
            };
            menuStrip.Items.Add(menuAbout);

            btnMenu.ContextMenuStrip = menuStrip;
            btnMenu.Click += (s, e) => menuStrip.Show(btnMenu, new Point(0, btnMenu.Height));
        }

        // ------------------------------------------------------------------
        //  Open Windows Security (Home page)
        // ------------------------------------------------------------------
        private void OpenWindowsSecurityHome()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "windowsdefender:",
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open Security Center: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenWindowsSecurityThreatSettings()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "windowsdefender://threatsettings",
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open Security Center: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenSecurityCenter_Click(object sender, EventArgs e)
        {
            OpenWindowsSecurityThreatSettings();
        }

        // ====================================================================
        //  C# POWERSHELL SCRIPTS EXECUTION
        // ====================================================================
        private bool RunPowerShellScript(string script, out string output, out string error)
        {
            output = "";
            error = "";
            try
            {
                string tempScript = Path.GetTempFileName() + ".ps1";
                File.WriteAllText(tempScript, script);

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-ExecutionPolicy Bypass -File \"{tempScript}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    try { File.Delete(tempScript); } catch { }

                    return process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // ------------------------------------------------------------------
        //  Check Tamper Protection status
        // ------------------------------------------------------------------
        private void CheckTamperStatus()
        {
            bool isOff = IsTamperProtectionOff();
            if (isOff)
                UpdateStatus("statusReady", Color.Gray);
            else
                UpdateStatus("statusTamperOn", Color.Orange);
        }

        private bool IsTamperProtectionOff()
        {
            try
            {
                string script = "Get-MpPreference | Select-Object -ExpandProperty DisableTamperProtection";
                string output, error;
                bool success = RunPowerShellScript(script, out output, out error);
                if (success && output.Trim() == "True")
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        // ====================================================================
        //  ENABLE / DISABLE BUTTONS (with button locking)
        // ====================================================================
        private void btnEnableDefender_Click(object sender, EventArgs e)
        {
            SetButtonsEnabled(false);
            try
            {
                UpdateStatus("statusEnabling", Color.Blue);
                this.Refresh();

                string script = DefenderScripts.GetEnableScript();
                bool success = RunPowerShellScript(script, out string output, out string error);

                if (success)
                {
                    MessageBox.Show(Languages.GetString("msgEnableSuccess"), "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus("statusEnabled", Color.Green);
                    UpdatePicture(true);
                }
                else
                {
                    MessageBox.Show(string.Format(Languages.GetString("msgEnableFailed"), error), "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("statusEnableFailed", Color.Red);
                }
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void btnDisableDefender_Click(object sender, EventArgs e)
        {
            if (!IsTamperProtectionOff())
            {
                string message = Languages.GetString("msgTamperOn") + Languages.GetString("msgTamperOnInstruction");
                DialogResult result = MessageBox.Show(
                    message,
                    Languages.GetString("msgTamperOnTitle"),
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button3
                );

                if (result == DialogResult.No)
                {
                    OpenWindowsSecurityThreatSettings();
                    UpdatePicture(true);
                    UpdateStatus("statusTamperOn", Color.Orange);
                    return;
                }
                else if (result == DialogResult.Cancel)
                {
                    UpdatePicture(true);
                    UpdateStatus("statusTamperOn", Color.Orange);
                    return;
                }
                // else (Yes) proceed to disable
            }

            // Proceed with disabling
            SetButtonsEnabled(false);
            try
            {
                UpdateStatus("statusDisabling", Color.Blue);
                this.Refresh();

                string script = DefenderScripts.GetDisableScript();
                bool success = RunPowerShellScript(script, out string output, out string error);

                if (success)
                {
                    MessageBox.Show(Languages.GetString("msgDisableSuccess"), "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus("statusDisabled", Color.Green);
                    UpdatePicture(false);
                }
                else
                {
                    MessageBox.Show(string.Format(Languages.GetString("msgDisableFailed"), error), "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("statusDisableFailed", Color.Red);
                }
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        // ====================================================================
        //  OTHER EVENT HANDLERS (placeholders)
        // ====================================================================
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}