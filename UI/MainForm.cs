using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ShoeStoreApp.Models;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class MainForm : BaseForm
    {
        private readonly AuthService _auth;
        private readonly CatalogService _catalog = new CatalogService();
        private readonly CartService _cart = new CartService();

        private List<Product> _all;
        private string _selectedCategory = "Все категории";
        private TextBox _search;
        private ComboBox _categories;
        private CheckBox _sortAsc;
        private FlowLayoutPanel _flow;

        public MainForm(AuthService auth) : base("Чудо Обувь — Каталог")
        {
            _auth = auth;
            Width = 1180; Height = 720;
            BuildToolbar();
            BuildCatalogPanel();
            LoadData();

            var fio = new Label
            {
                   AutoSize = false,
                 Width = 320,
                 Height = 24,
                 TextAlign = ContentAlignment.MiddleRight,
                 Anchor = AnchorStyles.Top | AnchorStyles.Right,
                 Font = Theme.Body,                      
                 ForeColor = Color.Black,
                 BackColor = Color.Transparent,          
                 Location = new Point(ClientSize.Width - 330, 52),   
                 Text = _auth.IsAuthenticated ? _auth.CurrentUser.FullName : "Гость"
            };
            Controls.Add(fio);
            fio.BringToFront();
        }

        private void BuildToolbar()
        {
            var bar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            Controls.Add(bar);

            _search = new TextBox { Location = new Point(12, 12), Width = 280, Font = Theme.Body };
            _search.TextChanged += (s, e) => ApplyFilters();
            bar.Controls.Add(_search);

            _categories = new ComboBox { Location = new Point(304, 12), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body };
            _categories.SelectedIndexChanged += (s, e) => { _selectedCategory = (string)_categories.SelectedItem; ApplyFilters(); };
            bar.Controls.Add(_categories);

            _sortAsc = new CheckBox { Text = "Цена: по возрастанию", Location = new Point(516, 14), AutoSize = true, Font = Theme.Body };
            _sortAsc.CheckedChanged += (s, e) => ApplyFilters();
            bar.Controls.Add(_sortAsc);

            if (_auth.IsAuthenticated)
            {
                var btnCart = new Button
                {
                    Text = "Корзина",
                    Location = new Point(760, 10),
                    Size = new Size(110, 30),
                    BackColor = Theme.Accent,
                    FlatStyle = FlatStyle.Flat,
                    Font = Theme.Body
                };
                btnCart.Click += (s, e) => new CartForm(_auth, _cart).ShowDialog();
                bar.Controls.Add(btnCart);
            }

            if (_auth.IsAdmin || _auth.IsManager)
            {
                var btnOrders = new Button
                {
                    Text = "Заказы",
                    Location = new Point(880, 10),
                    Size = new Size(110, 30),
                    BackColor = Theme.Secondary,
                    FlatStyle = FlatStyle.Flat,
                    Font = Theme.Body
                };
                btnOrders.Click += (s, e) => new OrdersForm(_auth, _cart).ShowDialog();
                bar.Controls.Add(btnOrders);
            }

            if (_auth.IsAdmin)
            {
                var btnProducts = new Button
                {
                    Text = "Товары",
                    Location = new Point(1000, 10),
                    Size = new Size(110, 30),
                    BackColor = Theme.Secondary,
                    FlatStyle = FlatStyle.Flat,
                    Font = Theme.Body
                };
                btnProducts.Click += (s, e) => { new ProductEditorForm().ShowDialog(); LoadData(); };
                bar.Controls.Add(btnProducts);
            }
        }

        private void BuildCatalogPanel()
        {
            _flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10), BackColor = Color.White };
            Controls.Add(_flow);
            _flow.BringToFront();
        }

        private void LoadData()
        {
            try
            {
                _all = _catalog.Load();
                _categories.Items.Clear();
                _categories.Items.Add("Все категории");
                foreach (var c in _catalog.GetCategories().Select(c => c.Name))
                    _categories.Items.Add(c);
                _categories.SelectedIndex = 0;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки каталога: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _catalog.Filter(_all, _search.Text, _selectedCategory, _sortAsc.Checked);
            _flow.SuspendLayout();
            _flow.Controls.Clear();
            foreach (var p in filtered) _flow.Controls.Add(BuildCard(p));
            _flow.ResumeLayout();
        }

        private Control BuildCard(Product p)
        {
            var card = new Panel
            {
                Width = 340,
                Height = 200,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = p.TotalQuantity <= 3 ? Theme.LowStock : Color.White,
                Margin = new Padding(8)
            };

            card.Controls.Add(new PictureBox
            {
                Image = ImageLoader.Load(p.Image, 110, 110),
                Location = new Point(8, 8),
                Size = new Size(110, 110),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            });

            int x = 126;
            card.Controls.Add(new Label
            {
                Text = $"{p.CategoryName} / {p.SubcategoryName}",
                Font = Theme.Small, ForeColor = Color.DimGray, AutoSize = true,
                Location = new Point(x, 8), MaximumSize = new Size(200, 0)
            });
            card.Controls.Add(new Label { Text = p.Name, Font = Theme.H2, AutoSize = false, Width = 200, Height = 38, Location = new Point(x, 24) });
            card.Controls.Add(new Label { Text = "Произв.: " + (p.Production ?? "-"), Font = Theme.Small, AutoSize = true, Location = new Point(x, 64) });
            card.Controls.Add(new Label
            {
                Text = "Состав: " + (p.Composition ?? "-"),
                Font = Theme.Small, AutoSize = false, Width = 200, Height = 32, Location = new Point(x, 82)
            });

            string priceText = p.HasDiscount
                ? $"{p.FinalPrice:0.00} ₽  (старая {p.Price:0.00} ₽)"
                : $"{p.Price:0.00} ₽";
            card.Controls.Add(new Label
            {
                Text = priceText,
                Font = Theme.Body,
                ForeColor = p.HasDiscount ? Color.DarkRed : Color.Black,
                AutoSize = true,
                Location = new Point(x, 116)
            });
            card.Controls.Add(new Label
            {
                Text = $"Остаток: {p.TotalQuantity}",
                Font = Theme.Small,
                ForeColor = p.TotalQuantity <= 3 ? Color.DarkRed : Color.DimGray,
                AutoSize = true,
                Location = new Point(x, 140)
            });

            var btnOpen = new Button
            {
                Text = "Подробнее",
                Location = new Point(x, 162),
                Size = new Size(120, 28),
                BackColor = Theme.Accent,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.Body
            };
            btnOpen.Click += (s, e) => { using (var f = new ProductCardForm(p, _auth, _cart)) f.ShowDialog(); };
            card.Controls.Add(btnOpen);

            return card;
        }
    }
}