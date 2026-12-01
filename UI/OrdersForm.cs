using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Models;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class OrdersForm : BaseForm
    {
        private readonly AuthService _auth;
        private readonly CartService _cart;
        private readonly OrderService _orders = new OrderService();
        private DataGridView _grid;

        public OrdersForm(AuthService auth, CartService cart) : base("Заказы")
        {
            _auth = auth; _cart = cart;
            Width = 900; Height = 560;

            _grid = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(850, 380),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "Id", Width = 60 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата",
                DataPropertyName = "OrderDate",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Клиент", DataPropertyName = "UserFullName", Width = 260 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма",
                DataPropertyName = "TotalSum",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" }
            });
            _grid.DataSource = new BindingSource { DataSource = _orders.GetAll() };
            Controls.Add(_grid);

            var btnView = new Button { Text = "Состав заказа", Location = new Point(20, 480), Size = new Size(180, 34), BackColor = Theme.Secondary, FlatStyle = FlatStyle.Flat };
            btnView.Click += (s, e) => ShowItems();
            Controls.Add(btnView);

            if (_auth.IsManager || _auth.IsAdmin)
            {
                var btnAdd = new Button { Text = "Новый заказ", Location = new Point(210, 480), Size = new Size(160, 34), BackColor = Theme.Accent, FlatStyle = FlatStyle.Flat };
                btnAdd.Click += (s, e) =>
                {
                    if (_cart.Items.Count == 0) { MessageBox.Show("Сначала добавьте товары в корзину."); return; }
                    using (var f = new CheckoutForm(_auth, _cart)) f.ShowDialog();
                    _grid.DataSource = new BindingSource { DataSource = _orders.GetAll() };
                };
                Controls.Add(btnAdd);

                var btnDelete = new Button { Text = "Удалить заказ", Location = new Point(380, 480), Size = new Size(160, 34), BackColor = Theme.Secondary, FlatStyle = FlatStyle.Flat };
                btnDelete.Click += (s, e) =>
                {
                    if (_grid.CurrentRow?.DataBoundItem is Order o)
                    {
                        if (MessageBox.Show("Удалить заказ №" + o.Id + "?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            try
                            {
                                _orders.Delete(o.Id);
                                _grid.DataSource = new BindingSource { DataSource = _orders.GetAll() };
                            }
                            catch (System.Exception ex) { MessageBox.Show(ex.Message); }
                        }
                    }
                };
                Controls.Add(btnDelete);
            }

            if (_auth.IsAdmin)
            {
                var btnEdit = new Button { Text = "Редактировать", Location = new Point(550, 480), Size = new Size(160, 34), BackColor = Theme.Accent, FlatStyle = FlatStyle.Flat };
                btnEdit.Click += (s, e) =>
                {
                    if (_grid.CurrentRow?.DataBoundItem is Order o)
                        using (var f = new OrderEditForm(o)) f.ShowDialog();
                    _grid.DataSource = new BindingSource { DataSource = _orders.GetAll() };
                };
                Controls.Add(btnEdit);
            }
        }

        private void ShowItems()
        {
            if (_grid.CurrentRow?.DataBoundItem is Order o)
            {
                using (var f = new BaseForm("Состав заказа №" + o.Id))
                {
                    f.Width = 700; f.Height = 420;
                    f.Controls.Add(new DataGridView
                    {
                        Location = new Point(20, 90),
                        Size = new Size(640, 280),
                        AutoGenerateColumns = true,
                        ReadOnly = true,
                        DataSource = new BindingSource { DataSource = o.Items },
                        BackgroundColor = Color.White
                    });
                    f.ShowDialog();
                }
            }
        }
    }
}