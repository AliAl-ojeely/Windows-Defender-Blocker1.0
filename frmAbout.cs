using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsDefenderBlocker_1._0
{
    public partial class frmAbout : Form
    {
        private Label lblEmailLabel;
        private LinkLabel lnkEmail;
        private Label lblGitHubLabel;
        private LinkLabel lnkGitHub;
        private Label lblVersion;

        public frmAbout()
        {
            InitializeComponent();
        }

        private void frmAbout_Load(object sender, EventArgs e)
        {
            this.Text = Languages.GetString("msgAboutTitle");
            this.ClientSize = new Size(350, 120);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 20;
            int spacing = 25;

            // Email Label
            lblEmailLabel = new Label();
            lblEmailLabel.AutoSize = true;
            lblEmailLabel.Font = new Font("Cairo", 12F);
            lblEmailLabel.Location = new Point(20, y);
            lblEmailLabel.Text = Languages.GetString("aboutEmailLabel");
            this.Controls.Add(lblEmailLabel);

            // Email LinkLabel
            lnkEmail = new LinkLabel();
            lnkEmail.AutoSize = true;
            lnkEmail.Font = new Font("Cairo", 12F);
            lnkEmail.Location = new Point(lblEmailLabel.Right + 5, y);
            lnkEmail.Text = "alialojeely@gmail.com";
            lnkEmail.Links.Add(0, lnkEmail.Text.Length, "mailto:alialojeely@gmail.com");
            lnkEmail.LinkClicked += (s, ev) =>
            {
                if (ev.Link.LinkData is string target)
                    Process.Start(target);
            };
            this.Controls.Add(lnkEmail);

            // GitHub Label
            y += spacing;
            lblGitHubLabel = new Label();
            lblGitHubLabel.AutoSize = true;
            lblGitHubLabel.Font = new Font("Cairo", 12F);
            lblGitHubLabel.Location = new Point(20, y);
            lblGitHubLabel.Text = Languages.GetString("aboutGitHubLabel");
            this.Controls.Add(lblGitHubLabel);

            // GitHub LinkLabel
            lnkGitHub = new LinkLabel();
            lnkGitHub.AutoSize = true;
            lnkGitHub.Font = new Font("Cairo", 12F);
            lnkGitHub.Location = new Point(lblGitHubLabel.Right + 5, y);
            lnkGitHub.Text = "https://github.com/AliAl-ojeely";
            lnkGitHub.Links.Add(0, lnkGitHub.Text.Length, lnkGitHub.Text);
            lnkGitHub.LinkClicked += (s, ev) =>
            {
                if (ev.Link.LinkData is string target)
                    Process.Start(target);
            };
            this.Controls.Add(lnkGitHub);

            // Version Label
            y += spacing;
            lblVersion = new Label();
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Cairo", 12F);
            lblVersion.Location = new Point(20, y);
            lblVersion.Text = Languages.GetString("aboutVersion");
            this.Controls.Add(lblVersion);

            // Update texts when language changes
            Languages.LanguageChanged += (s, ev) =>
            {
                this.Text = Languages.GetString("msgAboutTitle");
                lblEmailLabel.Text = Languages.GetString("aboutEmailLabel");
                lblGitHubLabel.Text = Languages.GetString("aboutGitHubLabel");
                lblVersion.Text = Languages.GetString("aboutVersion");
            };
        }
    }
}