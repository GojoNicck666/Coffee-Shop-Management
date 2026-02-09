using CoffeeShopManagement.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            Label lblUsername = new Label();
            Label lblPassword = new Label();

            // Username Label
            lblUsername.Text = "Username";
            lblUsername.Location = new System.Drawing.Point(20, 20);
            this.Controls.Add(lblUsername);

            // Username TextBox
            txtUsername.Location = new System.Drawing.Point(20, 40);
            txtUsername.Width = 200;
            this.Controls.Add(txtUsername);

            // Password Label
            lblPassword.Text = "Password";
            lblPassword.Location = new System.Drawing.Point(20, 80);
            this.Controls.Add(lblPassword);

            // Password TextBox
            txtPassword.Location = new System.Drawing.Point(20, 100);
            txtPassword.Width = 200;
            txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(txtPassword);

            // Login Button
            btnLogin.Text = "Login";
            btnLogin.Location = new System.Drawing.Point(20, 140);
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);

            // Form Settings
            this.Text = "Login";
            this.ClientSize = new System.Drawing.Size(260, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new CoffeeDbContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);

                    if (user != null)
                    {
                        MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        MainForm mainForm = new MainForm();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
