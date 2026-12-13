using System;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace CricketManagementSystem1
{
    public partial class LoginForm : Form
    {
        private Label lblTitle, lblUsername, lblPassword, lblrole,lblfullname;
        private TextBox txtUsername, txtPassword,txtrole,txtfullname;
        string cs = ConfigurationManager.ConnectionStrings["CricketDB"].ConnectionString;


        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private Button btnLogin;

        public LoginForm()
        {
            this.Text = "Login - Cricket Management System";
            this.Size = new Size(600, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label { Text = "System Login", Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(130, 25), AutoSize = true };

            lblUsername = new Label { Text = "Username:", Location = new Point(40, 80), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(40, 105), Width = 300 };

            lblPassword = new Label { Text = "Password:", Location = new Point(40, 145), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(40, 170), Width = 300, PasswordChar = '*' };

              lblfullname = new Label { Text = "fullname", Location = new Point(40,200), AutoSize = true };
            txtfullname = new TextBox { Location = new Point(40, 230), Width = 300 };

            lblrole = new Label { Text = "Role:", Location = new Point(40, 270), AutoSize = true };
            txtrole = new TextBox { Location = new Point(40, 300), Width = 300 };

            btnLogin = new Button { Text = "Login", Location = new Point(40, 370), Width = 300, Height = 35, BackColor = Color.DodgerBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnLogin.Click += BtnLogin_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lblUsername, txtUsername, lblPassword, txtPassword,lblfullname,txtfullname,lblrole,txtrole, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtfullname.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string role = txtrole.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(role) ||
                (role != "bowler" && role != "batsman" && role != "official" && role != "analyst"))
            {
                MessageBox.Show("Please enter a valid role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("RegisterUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@fullName", txtfullname.Text.Trim());

                cmd.Parameters.AddWithValue("@Role", txtrole.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("User successfully registered.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                
                    Form1 dashboard = new Form1();
                    dashboard.Show();
                    this.Hide();
                
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("That username already exists. Please choose another.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
    
       
       
    }
}