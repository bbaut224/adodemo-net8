// MainForm.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

public class MainForm : Form
{
    private DataGridView dgv;
    private DataGridView dgvCategory;
    private TabControl tabControl;
    private TextBox txtName, categoryName;
    private NumericUpDown numPrice;
    private Button btnAdd, btnUpdate, btnDelete, btnRefresh, btnCategoryAdd;

    public MainForm()
    {
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.Text = "Demo WinForms + MS SQL Server";
        this.Width = 800;
        this.Height = 500;

        tabControl = new TabControl { Left = 10, Top = 10, Width=740, Height=500};
        this.Controls.Add(tabControl);

        //Product
        var tabProducts = new TabPage("Products");
        dgv = new DataGridView { Left = 10, Top = 10, Width = 760, Height = 300, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgv.CellClick += Dgv_CellClick;
        tabProducts.Controls.Add(dgv); //Добавили на вкладку таблицу
        tabControl.TabPages.Add(tabProducts); // Добавили вкладку на фому

        //Category
        var tabCategory = new TabPage("Category");
        dgvCategory = new DataGridView { Left = 10, Top = 10, Width = 760, Height = 300, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        tabCategory.Controls.Add(dgvCategory);
        tabControl.TabPages.Add(tabCategory);
        //
        categoryName = new TextBox { Left = 2, Top = 316, Width = 300};
        btnCategoryAdd = new Button { Left = 230, Top = 360, Width = 100, Text = "Добавить"};
        btnCategoryAdd.Click += btnAddCategory;
        tabCategory.Controls.Add(categoryName);
        tabCategory.Controls.Add(btnCategoryAdd);

        var lblName = new Label { Left = 10, Top = 320, Text = "Name:", AutoSize = true };
        tabProducts.Controls.Add(lblName);
        txtName = new TextBox { Left = 70, Top = 316, Width = 300 };
        tabProducts.Controls.Add(txtName);

        var lblPrice = new Label { Left = 390, Top = 320, Text = "Price:", AutoSize = true };
        tabProducts.Controls.Add(lblPrice);
        numPrice = new NumericUpDown { Left = 440, Top = 316, Width = 120, DecimalPlaces = 2, Maximum = 1000000, Increment = 0.10M };
        tabProducts.Controls.Add(numPrice);

        btnAdd = new Button { Left = 10, Top = 360, Width = 100, Text = "Добавить" };
        btnAdd.Click += BtnAdd_Click;
        tabProducts.Controls.Add(btnAdd);

        btnUpdate = new Button { Left = 120, Top = 360, Width = 100, Text = "Обновить" };
        btnUpdate.Click += BtnUpdate_Click;
        tabProducts.Controls.Add(btnUpdate);

        btnDelete = new Button { Left = 230, Top = 360, Width = 100, Text = "Удалить" };
        btnDelete.Click += BtnDelete_Click;
        tabProducts.Controls.Add(btnDelete);

        btnRefresh = new Button { Left = 340, Top = 360, Width = 120, Text = "Обновить таблицу" };
        btnRefresh.Click += (s, e) => LoadData();
        tabProducts.Controls.Add(btnRefresh);
    }

    private void btnAddCategory(object? sender, EventArgs e)
    {
        var p = new Category { Name = categoryName.Text.Trim(), Description = "NONE" };
        DataAccess.AddCategory(p);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            var list = DataAccess.GetAllProducts();
            dgv.DataSource = list.Select(p => new { p.Id, p.Name, p.Price }).ToList();

            var listCategory = DataAccess.GetAllCategory();
            dgvCategory.DataSource = listCategory.Select(p => new { p.Id, p.Name, p.Description }).ToList();

            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearInputs()
    {
        txtName.Text = "";
        numPrice.Value = 0;
    }

    private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgv.Rows[e.RowIndex];
        txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        if (decimal.TryParse(row.Cells["Price"].Value?.ToString(), out var price))
            numPrice.Value = price;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            var p = new Product { Name = txtName.Text.Trim(), Price = numPrice.Value };
            if (string.IsNullOrWhiteSpace(p.Name))
            {
                MessageBox.Show("Заполните имя.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataAccess.AddProduct(p);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для обновления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idObj = dgv.SelectedRows[0].Cells["Id"].Value;
            if (!int.TryParse(idObj?.ToString(), out var id))
            {
                MessageBox.Show("Невозможно получить Id.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var p = new Product { Id = id, Name = txtName.Text.Trim(), Price = numPrice.Value };
            if (string.IsNullOrWhiteSpace(p.Name))
            {
                MessageBox.Show("Заполните имя.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataAccess.UpdateProduct(p);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idObj = dgv.SelectedRows[0].Cells["Id"].Value;
            if (!int.TryParse(idObj?.ToString(), out var id))
            {
                MessageBox.Show("Невозможно получить Id.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show("Удалить выбранный продукт?", "Подтвердите", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                DataAccess.DeleteProduct(id);
                LoadData();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
