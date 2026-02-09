using System;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class MainForm : Form
    {
        private Button btnUsers;
        private Button btnProducts;
        private Button btnOrders;
        private Button btnLogout;
        private Label lblTitle;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form settings
            this.Text = "Coffee Shop Dashboard";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Title label
            lblTitle = new Label()
            {
                Text = "Welcome to Coffee Shop",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(90, 20),
                ForeColor = Color.DarkSlateGray
            };

            // Manage Users Button
            btnUsers = new Button()
            {
                Text = "Manage Users",
                Size = new Size(200, 40),
                Location = new Point(90, 70),
                BackColor = Color.LightSteelBlue
            };
            btnUsers.Click += (s, e) => new UserForm().ShowDialog();

            // Manage Products Button
            btnProducts = new Button()
            {
                Text = "Manage Products",
                Size = new Size(200, 40),
                Location = new Point(90, 120),
                BackColor = Color.LightSteelBlue
            };
            btnProducts.Click += (s, e) => new ProductForm().ShowDialog();

            // Orders Button
            btnOrders = new Button()
            {
                Text = "Orders",
                Size = new Size(200, 40),
                Location = new Point(90, 170),
                BackColor = Color.LightSteelBlue
            };
            btnOrders.Click += (s, e) => new OrderForm().ShowDialog();

            // Logout Button
            btnLogout = new Button()
            {
                Text = "Logout",
                Size = new Size(200, 40),
                Location = new Point(90, 220),
                BackColor = Color.LightCoral
            };
            btnLogout.Click += (s, e) =>
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            };

            // Add controls to the form
            this.Controls.Add(lblTitle);
            this.Controls.Add(btnUsers);
            this.Controls.Add(btnProducts);
            this.Controls.Add(btnOrders);
            this.Controls.Add(btnLogout);
        }
    }
}
