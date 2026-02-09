using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;

namespace CoffeeShopManagement.Forms
{
    public class ProductForm : Form
    {
        private DataGridView dgvProducts;
        private TextBox txtName, txtPrice;
        private Button btnAdd;
        private CoffeeDbContext _context;

        public ProductForm()
        {
            _context = new CoffeeDbContext();
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.Text = "Product Management";
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblName = new Label() { Text = "Name", Left = 20, Top = 20 };
            Label lblPrice = new Label() { Text = "Price", Left = 20, Top = 60 };

            txtName = new TextBox() { Left = 100, Top = 20, Width = 200 };
            txtPrice = new TextBox() { Left = 100, Top = 60, Width = 200 };

            btnAdd = new Button() { Text = "Add Product", Left = 100, Top = 100, Width = 200 };
            btnAdd.Click += BtnAdd_Click;

            dgvProducts = new DataGridView()
            {
                Left = 20,
                Top = 150,
                Width = 540,
                Height = 200,
                AutoGenerateColumns = true
            };

            this.Controls.Add(lblName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtName);
            this.Controls.Add(txtPrice);
            this.Controls.Add(btnAdd);
            this.Controls.Add(dgvProducts);
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = new CoffeeDbContext())
                {
                    var list = db.Products.Select(p => new
                    {
                        p.ProductId,
                        p.Name,
                        p.Price,
                        p.Category,
                        p.Stock
                    }).ToList();

                    dgvProducts.DataSource = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Enter valid product name and price.");
                return;
            }

            var product = new Product
            {
                Name = txtName.Text,
                Price = price
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            MessageBox.Show("Product added.");
            LoadProducts();

            txtName.Clear();
            txtPrice.Clear();
        }
    }
}
