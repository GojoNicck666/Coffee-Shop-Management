using CoffeeShopManagement.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class UserForm : Form
    {
        private DataGridView dgvUsers;
        private TextBox txtUsername, txtPassword;
        private Button btnAdd, btnUpdate, btnDelete;
        private int selectedUserId = -1;

        public UserForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.Text = "User Management";
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvUsers = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(540, 150),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvUsers.CellClick += DgvUsers_CellClick;

            Label lblUsername = new Label() { Text = "Username", Location = new System.Drawing.Point(20, 170) };
            Label lblPassword = new Label() { Text = "Password", Location = new System.Drawing.Point(240, 170) };

            txtUsername = new TextBox() { Location = new System.Drawing.Point(20, 190), Width = 200 };
            txtPassword = new TextBox() { Location = new System.Drawing.Point(240, 190), Width = 200 };


            btnAdd = new Button() { Text = "Add", Location = new System.Drawing.Point(460, 190), Width = 100 };
            btnUpdate = new Button() { Text = "Update", Location = new System.Drawing.Point(460, 230), Width = 100 };
            btnDelete = new Button() { Text = "Delete", Location = new System.Drawing.Point(460, 270), Width = 100 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            this.Controls.Add(dgvUsers);
            this.Controls.Add(txtUsername);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
        }

        private void LoadUsers()
        {
            using (var context = new CoffeeDbContext())
            {
                var users = context.Users.ToList(); // Example query
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var context = new CoffeeDbContext())
            {
                var users = context.Users.ToList(); // Example query
            }
            LoadUsers();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0) return;
            using (var context = new CoffeeDbContext())
            {
                var users = context.Users.ToList(); // Example query
            }
            LoadUsers();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0) return;
            using (var context = new CoffeeDbContext())
            {
                var users = context.Users.ToList(); // Example query
            }
            LoadUsers();
            ClearFields();
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedUserId = Convert.ToInt32(dgvUsers.Rows[e.RowIndex].Cells["Id"].Value);
                txtUsername.Text = dgvUsers.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                txtPassword.Text = ""; // For security, do not show password
            }
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            selectedUserId = -1;
        }
    }
}
