using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Models;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class ProductCardForm : BaseForm
    {
        private readonly Product _p;
        private readonly AuthService _auth;
        private readonly CartService _cart;
        private readonly CatalogService _catalog = new CatalogService();
        private ListBox _sizes;
        private NumericUpDown _qty;

        public ProductCardForm(Product p, AuthService auth, CartService cart) : base("Карточка товара")
        {
            _p = p; _auth = auth; _cart = cart;
            Width = 760; Height = 540;

            Controls.Add(new PictureBox
            {
                Image = ImageLoader.Load(p.Image, 220, 220),
                Location = new Point(20, 90),
                Size = new Size(220, 220),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            });

            Controls.Add(new Label { Text = p.Name, Font = Theme.H1, Location = new Point(260, 90), AutoSize = false, Width = 460, Height = 52 });
            Controls.Add(new Label { Text = "Категория: " + p.CategoryName + " / " + p.SubcategoryName, Location = new Point(260, 150), AutoSize = true, Font = Theme.Body });
            Controls.Add(new Label { Text = "Производство: " + (p.Production ?? "-"), Location = new Point(260, 175), AutoSize = true, Font = Theme.Body });
            Controls.Add(new Label { Text = "Описание: " + (p.Description ?? "-"), Location = new Point(260, 200), AutoSize = false, Width = 460, Height = 60, Font = Theme.Body });
            Controls.Add(new Label { Text = "Состав: " + (p.Composition ?? "-"), Location = new Point(260, 270), AutoSize = false, Width = 460, Height = 40, Font = Theme.Body });

            string priceText = p.HasDiscount
                ? $"Цена со скидкой 25%: {p.FinalPrice:0.00} ₽   (база {p.Price:0.00} ₽)"
                : $"Цена: {p.Price:0.00} ₽";
            Controls.Add(new Label
            {
                Text = priceText,
                Location = new Point(260, 315),
                Font = Theme.H2,
                ForeColor = p.HasDiscount ? Color.DarkRed : Color.Black,
                AutoSize = true
            });

            Controls.Add(new Label { Text = "Доступные размеры:", Location = new Point(20, 330), Font = Theme.Body, AutoSize = true });
            _sizes = new ListBox { Location = new Point(20, 355), Width = 220, Height = 100, Font = Theme.Body };
            foreach (var s in _catalog.GetStock(p.Id)) _sizes.Items.Add(new SizeItem(s));
            Controls.Add(_sizes);

            if (_auth.IsAuthenticated)
            {
                Controls.Add(new Label { Text = "Количество:", Location = new Point(260, 355), Font = Theme.Body, AutoSize = true });
                _qty = new NumericUpDown { Location = new Point(260, 380), Width = 80, Minimum = 1, Maximum = 99, Value = 1 };
                Controls.Add(_qty);

                var btnAdd = new Button
                {
                    Text = "В корзину",
                    Location = new Point(360, 375),
                    Size = new Size(160, 34),
                    BackColor = Theme.Accent,
                    FlatStyle = FlatStyle.Flat,
                    Font = Theme.Body
                };
                btnAdd.Click += AddToCart;
                Controls.Add(btnAdd);
            }
            else
            {
                Controls.Add(new Label
                {
                    Text = "Войдите, чтобы оформить заказ.",
                    Location = new Point(260, 360),
                    Font = Theme.Body,
                    ForeColor = Color.DimGray,
                    AutoSize = true
                });
            }
        }

        private void AddToCart(object sender, EventArgs e)
        {
            if (_sizes.SelectedItem == null)
            {
                MessageBox.Show("Выберите размер.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var s = (SizeItem)_sizes.SelectedItem;
            int qty = (int)_qty.Value;
            if (qty > s.Stock.Quantity)
            {
                MessageBox.Show("Недостаточно товара на складе.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _cart.Add(_p, s.Stock, qty);
            MessageBox.Show("Добавлено в корзину.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private class SizeItem
        {
            public StockItem Stock;
            public SizeItem(StockItem s) { Stock = s; }
            public override string ToString() => $"{Stock.SizeValue} (остаток: {Stock.Quantity})";
        }
    }
}