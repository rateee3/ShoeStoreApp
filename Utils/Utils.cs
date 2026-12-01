using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShoeStoreApp.Utils
{
    public static class Theme
    {
        public static Color Background = Color.White;
        public static Color Secondary = Color.FromArgb(0xD2, 0xF6, 0xE7);
        public static Color Accent = Color.FromArgb(0x70, 0xB2, 0xAF);
        public static Color LowStock = Color.FromArgb(0xFF, 0x80, 0x80);
        public static string FontFamily = "Calibri";
        public static Font H1 = new Font(FontFamily, 16, FontStyle.Bold);
        public static Font H2 = new Font(FontFamily, 12, FontStyle.Bold);
        public static Font Body = new Font(FontFamily, 10);
        public static Font Small = new Font(FontFamily, 8);
    }

    public static class ImageLoader
    {
        public static Image Load(string fileName, int w = 96, int h = 96)
        {
            try
            {
                string path = null;
                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    var c = Path.Combine(Application.StartupPath, "Images", fileName);
                    if (File.Exists(c)) path = c;
                }
                if (path == null)
                {
                    var ph = Path.Combine(Application.StartupPath, "Images", "picture.png");
                    if (File.Exists(ph)) path = ph;
                }
                if (path == null) return null;
                using (var img = Image.FromFile(path)) return new Bitmap(img, w, h);
            }
            catch { return null; }
        }
    }

    public static class Validators
    {
        public static void NumericOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
                e.Handled = true;
        }
    }
}