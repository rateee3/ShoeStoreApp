using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class LoginForm : BaseForm
    {
        private readonly AuthService _auth = new AuthService();
        private TextBox _loginBox;

        public LoginForm() : base("Авторизация — Чудо Обувь")
        {
            Width = 480; Height = 260;

            Controls.Add(new Label { Text = "Логин пользователя:", Font = Theme.H2, AutoSize = true, Location = new Point(30, 100) });
            _loginBox = new TextBox { Location = new Point(30, 130), Width = 400, Font = Theme.Body };
            Controls.Add(_loginBox);

            var btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(30, 170),
                Width = 180,
                Height = 36,
                BackColor = Theme.Accent,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            btnLogin.Click += LoginClick;
            Controls.Add(btnLogin);

            var btnSkip = new Button
            {
                Text = "Продолжить без входа",
                Location = new Point(230, 170),
                Width = 200,
                Height = 36,
                BackColor = Theme.Secondary,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            btnSkip.Click += (s, e) => { Hide(); new MainForm(_auth).ShowDialog(); Close(); };
            Controls.Add(btnSkip);
        }

        private void LoginClick(object sender, EventArgs e)
        {
            try
            {
                if (_auth.Login(_loginBox.Text))
                {
                    Hide();
                    new MainForm(_auth).ShowDialog();
                    Close();
                }
                else
                    MessageBox.Show("Пользователь с таким логином не найден.",
                        "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}