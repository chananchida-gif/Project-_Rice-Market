using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class login_form1 : Form
    {
        
        private ricedatabase db = new ricedatabase();

        public login_form1()
        {
            InitializeComponent();
            
        }

        
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("กรุณากรอกอีเมลและรหัสผ่าน");
                return;
            }

            if (db.OpenConnection())
            {
                try
                {
                    
                    string query = "SELECT u.user_id, u.username FROM users u " +
                                   "JOIN customers c ON u.user_id = c.user_id " +
                                   "WHERE c.email = @email AND u.password = @password";

                    MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            
                            GlobalVariables.CurrentUserID = Convert.ToInt32(reader["user_id"]);

                            
                            UserSession.UserName = reader["username"].ToString();

                            
                            Page1_form form3 = new Page1_form();
                            form3.Show();

                            this.Hide(); 
                        }
                        else
                        {
                            MessageBox.Show("อีเมลหรือรหัสผ่านไม่ถูกต้อง");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }
        
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                LoginForm targetForm = new LoginForm();
                targetForm.Show();
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเปิดหน้า LoginForm ได้: " + ex.Message);
            }
        }

        
        private void linkAdminLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            Form_AdminKeyInput keyInputForm = new Form_AdminKeyInput();

            
            if (keyInputForm.ShowDialog() == DialogResult.OK)
            {
               
                this.Hide();

                
                Admin_Dashboard dashboard = new Admin_Dashboard("System Admin");
                dashboard.Show();

                
            }
        }

        
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Forgotpassword_form1 forgotForm = new Forgotpassword_form1();
                forgotForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ไม่สามารถเปิดหน้า 'ลืมรหัสผ่าน' ได้: {ex.Message}", "ข้อผิดพลาด");
            }
        }

    }
}