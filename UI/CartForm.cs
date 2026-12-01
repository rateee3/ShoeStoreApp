using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class CartForm : BaseForm
    {
        private readonly AuthService _auth;
        private readonly CartService _cart;
        private DataGridView _grid;
        private Label _total;

        public CartForm(AuthService auth, CartService cart) : base("Корзина")
        {
            _auth = auth; _cart = cart;
            Width = 780; Height = 520;

            _grid = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(730, 320),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Товар", DataPropertyName = "ProductName", Width = 260 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Размер", DataPropertyName = "SizeValue", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = "Quantity", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "UnitPrice", Width = 100 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "Sum", Width = 100 });
            _grid.DataSource = new BindingSource { DataSource = _cart.Items };
            Controls.Add(_grid);

            _total = new Label
            {
                Text = "Итого: " + _cart.Total.ToString("0.00") + " ₽",
                Font = Theme.H2,
                AutoSize = true,
                Location = new Point(20, 420)
            };
            Controls.Add(_total);

            var btnRemove = new Button
            {
                Text = "Удалить",
                Location = new Point(400, 420),
                Size = new Size(140, 34),
                BackColor = Theme.Secondary,
                FlatStyle = FlatStyle.Flat
            };
            btnRemove.Click += (s, e) =>
            {
                if (_grid.CurrentRow?.DataBoundItem is Models.CartItem it)
                {
                    _cart.Remove(it);
                    _grid.DataSource = null;
                    _grid.DataSource = new BindingSource { DataSource = _cart.Items };
                    _total.Text = "Итого: " + _cart.Total.ToString("0.00") + " ₽";
                }
            };
            Controls.Add(btnRemove);

            var btnCheckout = new Button
            {
                Text = "Оформить заказ",
                Location = new Point(560, 420),
                Size = new Size(180, 34),
                BackColor = Theme.Accent,
                FlatStyle = FlatStyle.Flat
            };
            btnCheckout.Click += (s, e) =>
            {
                if (_cart.Items.Count == 0) { MessageBox.Show("Корзина пуста."); return; }
                using (var f = new CheckoutForm(_auth, _cart)) f.ShowDialog();
                _grid.DataSource = null;
                _grid.DataSource = new BindingSource { DataSource = _cart.Items };
                _total.Text = "Итого: " + _cart.Total.ToString("0.00") + " ₽";
            };
            Controls.Add(btnCheckout);
        }
    }
}