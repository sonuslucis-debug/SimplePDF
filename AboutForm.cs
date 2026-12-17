using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SimplePdfReader
{
    public sealed class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowChrome.ApplyTitleBarTheme(this, ThemeManager.CurrentTheme == AppTheme.Dark);
        }

        private void InitializeComponent()
        {
            ThemePalette palette = ThemeManager.Current;

            this.Text = "About Simple PDF Reader";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(560, 460);
            this.BackColor = palette.Surface;
            this.Icon = MainForm.AppIcon;

            var logoBox = new PictureBox
            {
                Location = new Point(26, 26),
                Size = new Size(96, 96),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadLogo()
            };

            var titleLabel = new Label
            {
                AutoSize = true,
                Location = new Point(148, 24),
                Font = Brand.Font(18F, FontStyle.Bold),
                ForeColor = palette.Text,
                Text = "Simple PDF Reader"
            };

            var versionLabel = new Label
            {
                AutoSize = true,
                Location = new Point(151, 66),
                ForeColor = palette.TextDim,
                Text = $"Version {Application.ProductVersion}"
            };

            var descriptionLabel = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(380, 0),
                Location = new Point(148, 94),
                ForeColor = palette.Text,
                Text = "A simple PDF reader with no bells and whistles."
            };

            var separator = new Panel
            {
                Location = new Point(26, 158),
                Size = new Size(508, 1),
                BackColor = palette.Border
            };

            var creditsLabel = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(500, 0),
                Margin = new Padding(0, 0, 0, 16),
                ForeColor = palette.TextMuted,
                Text =
                    "PDF rendering by Mozilla PDF.js.\r\n" +
                    "Built with .NET 8, Windows Forms and WebView2.\r\n\r\n" +
                    "Design and branding by Sonus Lucis.\r\n\r\n" +
                    "Printing support, application icon and this About dialog by " +
                    "DeepSeek V4.1 Flash Free (OpenCode)."
            };

            var websiteLink = new LinkLabel
            {
                AutoSize = true,
                Margin = new Padding(0),
                Text = "sonuslucis.com",
                LinkColor = palette.AccentBright,
                ActiveLinkColor = palette.Text
            };
            websiteLink.LinkClicked += (_, _) => OpenWebsite("https://sonuslucis.com");

            var contentPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Location = new Point(26, 172),
                Width = 508
            };
            contentPanel.Controls.Add(creditsLabel);
            contentPanel.Controls.Add(websiteLink);

            var okButton = new BrandButton
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(450, 404),
                Size = new Size(84, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Style = BrandButtonStyle.Primary
            };

            this.Controls.AddRange(new Control[]
            {
                logoBox,
                titleLabel,
                versionLabel,
                descriptionLabel,
                separator,
                contentPanel,
                okButton
            });

            this.AcceptButton = okButton;
            this.CancelButton = okButton;
        }

        private static void OpenWebsite(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch
            {
                // Ignore failures if no default browser is available.
            }
        }

        private static Image? LoadLogo()
        {
            try
            {
                using Stream? stream = typeof(AboutForm).Assembly
                    .GetManifestResourceStream("SimplePdfReader.logo.png");
                if (stream == null)
                {
                    return null;
                }

                using var image = Image.FromStream(stream);
                return new Bitmap(image);
            }
            catch
            {
                return null;
            }
        }
    }
}
