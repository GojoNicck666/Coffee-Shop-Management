using System;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public partial class OrderForm : Form
    {
        private DataGridView dgvOrders;
        private TextBox txtUserId, txtProductId, txtQuantity;
        private Button btnAdd;
        private Label lblUserId, lblProductId, lblQuantity;

        public OrderForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            dgvOrders = new DataGridView
            {
                Location = new System.Drawing.Point(250, 20),
                Size = new System.Drawing.Size(500, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvOrders.Columns.Add("Id", "Order ID");
            dgvOrders.Columns.Add("UserId", "User ID");
            dgvOrders.Columns.Add("ProductId", "Product ID");
            dgvOrders.Columns.Add("Quantity", "Quantity");
            dgvOrders.Columns.Add("OrderDate", "Order Date");

            lblUserId = new Label { Text = "User ID", Location = new System.Drawing.Point(20, 20) };
            txtUserId = new TextBox { Location = new System.Drawing.Point(20, 40), Width = 200 };

            lblProductId = new Label { Text = "Product ID", Location = new System.Drawing.Point(20, 70) };
            txtProductId = new TextBox { Location = new System.Drawing.Point(20, 90), Width = 200 };

            lblQuantity = new Label { Text = "Quantity", Location = new System.Drawing.Point(20, 120) };
            txtQuantity = new TextBox { Location = new System.Drawing.Point(20, 140), Width = 200 };

            btnAdd = new Button { Text = "Add Order", Location = new System.Drawing.Point(20, 180), Width = 200 };
            btnAdd.Click += BtnAdd_Click;

            this.Text = "Order Management";
            this.ClientSize = new System.Drawing.Size(780, 300);

            this.Controls.AddRange(new Control[]
            {
                dgvOrders,
                txtUserId, lblUserId,
                txtProductId, lblProductId,
                txtQuantity, lblQuantity,
                btnAdd
            });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Example: Add the order to the DataGridView (replace with DB insert)
            dgvOrders.Rows.Add(
                dgvOrders.Rows.Count + 1,
                txtUserId.Text,
                txtProductId.Text,
                txtQuantity.Text,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            );

            MessageBox.Show("Order added.");
            txtUserId.Clear();
            txtProductId.Clear();
            txtQuantity.Clear();
        }
    }
}
