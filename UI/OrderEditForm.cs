using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Models;
using ShoeStoreApp.Services;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class OrderEditForm : BaseForm
    {
        private readonly Order _order;
        private readonly OrderService _orders = new OrderService();
        private DataGridView _items;
        private DateTimePicker _date;

        public OrderEditForm(Order order) : base("Редактирование заказа №" + order.Id)
        {
            _order = order;
            Width = 820; Height = 540;

            Controls.Add(new Label { Text = "Дата заказа:", Location = new Point(20, 94), AutoSize = true, Font = Theme.Body });
            _date = new DateTimePicker
            {
                Location = new Point(200, 90),
                Width = 220,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = order.OrderDate,
                Font = Theme.Body
            };
            Controls.Add(_date);

            _items = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(760, 290),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };
            _items.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProduct", HeaderText = "Товар", DataPropertyName = "ProductName", Width = 320, ReadOnly = true });
            _items.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSize", HeaderText = "Размер", DataPropertyName = "SizeValue", Width = 80, ReadOnly = true });
            _items.Columns.Add(new DataGridViewTextBoxColumn { Name = "colQuantity", HeaderText = "Количество", DataPropertyName = "Quantity", Width = 110 });
            _items.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrice", HeaderText = "Цена", DataPropertyName = "UnitPrice", Width = 100, ReadOnly = true });
            _items.DataSource = new BindingSource { DataSource = order.Items };
            Controls.Add(_items);

            var btnSave = new Button { Text = "Сохранить", Location = new Point(540, 450), Size = new Size(120, 34), BackColor = Theme.Accent, FlatStyle = FlatStyle.Flat };
            btnSave.Click += Save;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(670, 450), Size = new Size(110, 34), BackColor = Theme.Secondary, FlatStyle = FlatStyle.Flat };
            btnCancel.Click += (s, e) => Close();
            Controls.Add(btnCancel);
        }

        private void Save(object sender, EventArgs e)
        {
            try
            {
                // 1. Дата
                _orders.UpdateDate(_order.Id, _date.Value);
                _order.OrderDate = _date.Value;

                // 2. Позиции — идём по строкам DataGridView, а не по _order.Items.IndexOf
                foreach (DataGridViewRow row in _items.Rows)
                {
                    if (row.DataBoundItem is OrderItem it)
                    {
                        int newQty = it.Quantity;
                        var cell = row.Cells["colQuantity"];
                        if (cell.Value != null)
                            int.TryParse(cell.Value.ToString(), out newQty);

                        if (newQty != it.Quantity && newQty > 0)
                        {
                            _orders.UpdateItemQuantity(_order.Id, it.ProductId, it.SizeId, newQty);
                            it.Quantity = newQty;
                        }
                    }
                }

                _items.Refresh();
                MessageBox.Show("Изменения сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}