using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class CheckoutForm : BaseForm
    {
        private readonly AuthService _auth;
        private readonly CartService _cart;
        private readonly OrderService _orderService = new OrderService();

        public CheckoutForm(AuthService auth, CartService cart) : base("Оформление заказа")
        {
            _auth = auth; _cart = cart;
            Width = 460; Height = 260;

            Controls.Add(new Label { Text = "ФИО клиента:", Location = new Point(20, 90), AutoSize = true, Font = Theme.Body });
            Controls.Add(new TextBox { Text = auth.CurrentUser.FullName, ReadOnly = true, Location = new Point(20, 120), Width = 400 });
            Controls.Add(new Label { Text = "Сумма к оплате: " + cart.Total.ToString("0.00") + " ₽", Location = new Point(20, 155), AutoSize = true, Font = Theme.H2 });

            var btn = new Button
            {
                Text = "Подтвердить",
                Location = new Point(20, 190),
                Size = new Size(200, 34),
                BackColor = Theme.Accent,
                FlatStyle = FlatStyle.Flat
            };
            btn.Click += (s, e) =>
            {
                try
                {
                    _orderService.Place(_auth.CurrentUser.Id, _cart.Items);
                    _cart.Clear();
                    MessageBox.Show("Заказ оформлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка оформления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Controls.Add(btn);
        }
    }
}