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
        // ฐานข้อมูล
        private ricedatabase db = new ricedatabase();

        // ตัวแปรสำหรับเก็บ User ID ที่ส่งมาจาก Form1
        private int currentUserId;

        // Constructor ที่รับค่า userId จาก Form1
        public Forgotpassword_form2(int userId)
        {
            InitializeComponent();
            this.currentUserId = userId;
        }

        // Constructor เปล่า (เผื่อไว้สำหรับ Designer แต่อย่าใช้เรียกจริง)
        public Forgotpassword_form2()
        {
            InitializeComponent();
        }
        private void btn_change_Click(object sender, EventArgs e)
        {
            // 1. อ่านค่ารหัสผ่านใหม่และยืนยันรหัสผ่าน
            // (ไม่ต้องอ่านค่า txt_token แล้ว)
            string newPassword = textBox3.Text.Trim();
            string confirmPassword = textBox2.Text.Trim();

            // 2. ตรวจสอบความถูกต้องของข้อมูล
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
                    // คำสั่ง Update รหัสผ่านใหม่ไปยังตาราง users โดยใช้ userId ที่รับมา
                    string updatePasswordQuery = "UPDATE users SET password = @newPassword WHERE user_id = @userId";

                    MySqlCommand updateCmd = new MySqlCommand(updatePasswordQuery, db.GetConnection());
                    updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCmd.Parameters.AddWithValue("@userId", currentUserId);

                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จ! กรุณาเข้าสู่ระบบด้วยรหัสผ่านใหม่", "สำเร็จ");

                        // 4. ปิดหน้านี้และเปิดหน้า Login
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
                // 1. สร้างหน้า Login ใหม่
                Forgotpassword_form1 loginPage = new Forgotpassword_form1();

                // 2. แสดงหน้า Login
                loginPage.Show();

                // 3. ปิดหน้าลืมรหัสผ่าน (เพื่อไม่ให้เปิดค้างไว้)
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
            }
        }
    }
}