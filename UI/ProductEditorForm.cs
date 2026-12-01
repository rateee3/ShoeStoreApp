using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreApp.Data;
using ShoeStoreApp.Models;
using ShoeStoreApp.Utils;

namespace ShoeStoreApp.UI
{
    public class ProductEditorForm : BaseForm
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private DataGridView _grid;
        private TextBox _name, _production, _image, _description, _composition, _price, _category, _subcategory;
        private Product _current;

        public ProductEditorForm() : base("Управление товарами")
        {
            Width = 980; Height = 620;

            _grid = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(580, 460),
                AutoGenerateColumns = true,
                ReadOnly = true,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            _grid.DataSource = new BindingSource { DataSource = _repo.GetCatalog() };
            _grid.SelectionChanged += (s, e) => LoadSelected();
            Controls.Add(_grid);

            int y = 90;
            AddField("Наименование:", ref _name, ref y);
            AddField("Производство:", ref _production, ref y);
            AddField("Категория:", ref _category, ref y);
            AddField("Подкатегория:", ref _subcategory, ref y);
            AddField("Файл изображения:", ref _image, ref y);
            AddField("Состав:", ref _composition, ref y);
            AddField("Описание:", ref _description, ref y);
            AddField("Цена:", ref _price, ref y);
            _price.KeyPress += Validators.NumericOnly;

            var btnAdd = new Button { Text = "Добавить", Location = new Point(620, y + 10), Size = new Size(150, 32), BackColor = Theme.Accent, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += (s, e) => SaveNew();
            Controls.Add(btnAdd);

            var btnUpdate = new Button { Text = "Сохранить", Location = new Point(780, y + 10), Size = new Size(150, 32), BackColor = Theme.Secondary, FlatStyle = FlatStyle.Flat };
            btnUpdate.Click += (s, e) => SaveUpdate();
            Controls.Add(btnUpdate);

            var btnDelete = new Button { Text = "Удалить", Location = new Point(620, y + 50), Size = new Size(310, 32), BackColor = Theme.LowStock, FlatStyle = FlatStyle.Flat };
            btnDelete.Click += (s, e) => DeleteCurrent();
            Controls.Add(btnDelete);
        }

        private void AddField(string caption, ref TextBox box, ref int y)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(620, y), AutoSize = true, Font = Theme.Body });
            box = new TextBox { Location = new Point(620, y + 20), Width = 310, Font = Theme.Body };
            Controls.Add(box);
            y += 48;
        }

        private void LoadSelected()
        {
            if (_grid.CurrentRow?.DataBoundItem is Product p)
            {
                _current = p;
                _name.Text = p.Name;
                _production.Text = p.Production;
                _image.Text = p.Image;
                _description.Text = p.Description;
                _composition.Text = p.Composition;
                _price.Text = p.Price.ToString("0.00");
                _category.Text = p.CategoryName;
                _subcategory.Text = p.SubcategoryName;
            }
        }

        private Product BuildFromFields()
        {
            int subId = _repo.GetSubcategoryId(_category.Text.Trim(), _subcategory.Text.Trim());
            if (subId == 0) throw new Exception("Категория/подкатегория не найдены.");
            if (!decimal.TryParse(_price.Text, out var price) || price <= 0)
                throw new Exception("Некорректная цена.");
            return new Product
            {
                Id = _current?.Id ?? 0,
                SubcategoryId = subId,
                Name = _name.Text.Trim(),
                Production = _production.Text.Trim(),
                Image = _image.Text.Trim(),
                Description = _description.Text.Trim(),
                Composition = _composition.Text.Trim(),
                Price = price
            };
        }

        private void SaveNew()
        {
            try { _repo.Insert(BuildFromFields()); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SaveUpdate()
        {
            if (_current == null) return;
            try { _repo.Update(BuildFromFields()); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DeleteCurrent()
        {
            if (_current == null) return;
            if (MessageBox.Show("Удалить товар «" + _current.Name + "»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _repo.Delete(_current.Id); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Reload()
        {
            _grid.DataSource = new BindingSource { DataSource = _repo.GetCatalog() };
            _current = null;
        }
    }
}