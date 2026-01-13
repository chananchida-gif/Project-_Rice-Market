using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Project__Rice_Market
{
    public partial class Forgotpassword_form2 : Form
    {
        
        private ricedatabase db = new ricedatabase();

        
        private int currentUserId;

        
        public Forgotpassword_form2(int userId)
        {
            InitializeComponent();
            this.currentUserId = userId;
        }

       
        public Forgotpassword_form2()
        {
            InitializeComponent();
        }
        private void btn_change_Click(object sender, EventArgs e)
        {
            
            string newPassword = textBox3.Text.Trim();
            string confirmPassword = textBox2.Text.Trim();


            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("กรุณากรอกรหัสผ่านใหม่และยืนยันรหัสผ่าน", "ข้อมูลไม่ครบ");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("รหัสผ่านใหม่และยืนยันรหัสผ่านไม่ตรงกัน", "ข้อผิดพลาด");
                return;
            }

            // 3. อัปเดตรหัสผ่านลงฐานข้อมูล
            if (db.OpenConnection())
            {
                try
                {
                    
                    string updatePasswordQuery = "UPDATE users SET password = @newPassword WHERE user_id = @userId";

                    MySqlCommand updateCmd = new MySqlCommand(updatePasswordQuery, db.GetConnection());
                    updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCmd.Parameters.AddWithValue("@userId", currentUserId);

                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จ! กรุณาเข้าสู่ระบบด้วยรหัสผ่านใหม่", "สำเร็จ");

                       
                        login_form1 loginForm = new login_form1();
                        loginForm.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("ไม่สามารถเปลี่ยนรหัสผ่านได้ (ไม่พบ User ID)", "ข้อผิดพลาด");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการเปลี่ยนรหัสผ่าน: " + ex.Message, "ข้อผิดพลาด");
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }


        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                
                Forgotpassword_form1 loginPage = new Forgotpassword_form1();


                loginPage.Show();

               
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
            }
        }
    }
}