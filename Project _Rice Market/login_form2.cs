using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class login_form2 : Form
    {
        private ricedatabase db = new ricedatabase();
        private string tempSelectedPath = ""; 

        public login_form2()
        {
            InitializeComponent();
        }

       
        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        tempSelectedPath = openFileDialog.FileName;
                        
                        using (var stream = new FileStream(tempSelectedPath, FileMode.Open, FileAccess.Read))
                        {
                            UpPhoto.Image = Image.FromStream(stream);
                        }
                        UpPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex) { MessageBox.Show("โหลดรูปผิดพลาด: " + ex.Message); }
                }
            }
        }

        
        private void but2_Click(object sender, EventArgs e)
        {
         //   
            string username = textBox3.Text.Trim();   
            string firstName = textBox6.Text.Trim();   
            string phone = textBox2.Text.Trim();       
            string password = textBox4.Text.Trim();    
            string confirmPass = textBox5.Text.Trim(); 
            string email = textBox1.Text.Trim();      

            
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("กรุณากรอก Username และ Password ให้ครบถ้วน");
                return;
            }

            if (password != confirmPass)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน กรุณาตรวจสอบอีกครั้ง");
                return;
            }

            
            if (db.OpenConnection())
            {
                
                string checkUserSql = "SELECT COUNT(*) FROM users WHERE username = @u";
                MySqlCommand cmdCheck = new MySqlCommand(checkUserSql, db.GetConnection());
                cmdCheck.Parameters.AddWithValue("@u", username);
                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Username นี้มีผู้ใช้งานแล้ว กรุณาใช้ชื่ออื่น");
                    db.CloseConnection();
                    return;
                }

                
                MySqlTransaction tr = db.GetConnection().BeginTransaction();

                try
                {
                    
                    string fileNameInDb = "";
                    if (!string.IsNullOrEmpty(tempSelectedPath))
                    {
                        string folderPath = Path.Combine(Application.StartupPath, "ProfileImages");
                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        fileNameInDb = Guid.NewGuid().ToString() + Path.GetExtension(tempSelectedPath);
                        File.Copy(tempSelectedPath, Path.Combine(folderPath, fileNameInDb), true);
                    }

                    
                    string sqlUser = "INSERT INTO users (username, password, fullname, role) VALUES (@u, @p, @f, 'customer')";
                    MySqlCommand cmdUser = new MySqlCommand(sqlUser, db.GetConnection(), tr);
                    cmdUser.Parameters.AddWithValue("@u", username);
                    cmdUser.Parameters.AddWithValue("@p", password); 
                    cmdUser.Parameters.AddWithValue("@f", firstName);
                    cmdUser.ExecuteNonQuery();

                    
                    long newUserId = cmdUser.LastInsertedId;

                    
                    string sqlCust = @"INSERT INTO customers (user_id, first_name, email, phone_number, profile_image, created_at) 
                                     VALUES (@id, @fn, @em, @ph, @img, NOW())";
                    MySqlCommand cmdCust = new MySqlCommand(sqlCust, db.GetConnection(), tr);
                    cmdCust.Parameters.AddWithValue("@id", newUserId);
                    cmdCust.Parameters.AddWithValue("@fn", firstName);
                    cmdCust.Parameters.AddWithValue("@em", email);
                    cmdCust.Parameters.AddWithValue("@ph", phone);
                    cmdCust.Parameters.AddWithValue("@img", fileNameInDb);
                    cmdCust.ExecuteNonQuery();

                    
                    tr.Commit();

                    MessageBox.Show("สมัครสมาชิกสำเร็จ!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    
                    tr.Rollback();
                    MessageBox.Show("เกิดข้อผิดพลาดในการสมัคร: " + ex.Message);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void login_form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
    }
}