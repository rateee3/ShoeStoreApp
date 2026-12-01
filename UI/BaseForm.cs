using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class BaseForm : Form
    {
        public BaseForm(string title)
        {
            Text = title;
            Font = Theme.Body;
            BackColor = Theme.Background;
            StartPosition = FormStartPosition.CenterScreen;
            try
            {
                var ic = System.IO.Path.Combine(Application.StartupPath, "Images", "icon.ico");
                if (System.IO.File.Exists(ic)) Icon = new Icon(ic);
            }
            catch { }
            BuildHeader(title);
        }

        private void BuildHeader(string title)
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Secondary };
            Controls.Add(header);
            var logo = new PictureBox { Size = new Size(48, 48), Location = new Point(12, 8), SizeMode = PictureBoxSizeMode.Zoom };
            try
            {
                var lp = System.IO.Path.Combine(Application.StartupPath, "Images", "logo.png");
                if (System.IO.File.Exists(lp)) logo.Image = Image.FromFile(lp);
            }
            catch { }
            header.Controls.Add(logo);
            header.Controls.Add(new Label
            {
                Text = title,
                Font = Theme.H1,
                AutoSize = true,
                Location = new Point(70, 18),
                ForeColor = Color.Black
            });
        }
    }
}