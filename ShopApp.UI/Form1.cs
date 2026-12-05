using System;
using System.Linq;
using System.Windows.Forms;
using ShopApp.Data;

namespace ShopApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IProductRepository _repo = new ProductRepository();
        private int _selectedProductId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _repo.GetCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kateqoriyalar yüklənərkən xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = _repo.GetAll()
                    .Select(p => new
                    {
                        Id = p.ProductId,
                        Ad = p.Name,
                        Qiymət = p.Price,
                        Stok = p.Stock,
                        Kateqoriya = p.Category != null ? p.Category.Name : "",
                        CategoryId = p.CategoryId
                    })
                    .ToList();

                dgvProducts.DataSource = products;

                if (dgvProducts.Columns["CategoryId"] != null)
                {
                    dgvProducts.Columns["CategoryId"].Visible = false;
                }

                dgvProducts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məhsullar yüklənərkən xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInputs()
        {
            _selectedProductId = 0;
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private bool ValidateInputs(out string name, out decimal price, out int stock, out int categoryId)
        {
            name = txtName.Text.Trim();
            string priceText = txtPrice.Text.Trim();
            string stockText = txtStock.Text.Trim();
            price = 0;
            stock = 0;
            categoryId = 0;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(priceText) ||
                string.IsNullOrWhiteSpace(stockText) ||
                cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(priceText, out price) || price <= 0)
            {
                MessageBox.Show("Qiymət 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(stockText, out stock) || stock < 0)
            {
                MessageBox.Show("Stok 0 və ya müsbət tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            return true;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            _selectedProductId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Ad"].Value.ToString();
            txtPrice.Text = row.Cells["Qiymət"].Value.ToString();
            txtStock.Text = row.Cells["Stok"].Value.ToString();
            cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string name, out decimal price, out int stock, out int categoryId))
            {
                return;
            }

            try
            {
                Product product = new Product
                {
                    Name = name,
                    Price = price,
                    Stock = stock,
                    CategoryId = categoryId
                };

                _repo.Add(product);
                MessageBox.Show("Məhsul uğurla əlavə edildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Əlavə etmə zamanı xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən bir məhsul seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out string name, out decimal price, out int stock, out int categoryId))
            {
                return;
            }

            try
            {
                Product product = new Product
                {
                    ProductId = _selectedProductId,
                    Name = name,
                    Price = price,
                    Stock = stock,
                    CategoryId = categoryId
                };

                _repo.Update(product);
                MessageBox.Show("Məhsul uğurla yeniləndi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yeniləmə zamanı xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən bir məhsul seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçilmiş məhsulu silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repo.Delete(_selectedProductId);
                MessageBox.Show("Məhsul uğurla silindi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silmə zamanı xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}