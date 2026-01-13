using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class login_form1 : Form
    {
        // สร้าง object ของคลาสฐานข้อมูล
        private ricedatabase db = new ricedatabase();

        public login_form1()
        {
            InitializeComponent();
            // ลบ SetupAdminKeyInput(); ออกแล้ว เพราะไม่ต้องสร้างช่องกรอกรหัสเอง
        }

        // =========================================================
        // 1. ส่วนล็อกอินลูกค้า (Customer Login)
        // =========================================================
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
                    // --- แก้ไข SQL ให้ดึง username ออกมาด้วย ---
                    string query = "SELECT u.user_id, u.username FROM users u " +
                                   "JOIN customers c ON u.user_id = c.user_id " +
                                   "WHERE c.email = @email AND u.password = @password";

                    MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    // เปลี่ยนมาใช้ ExecuteReader เพื่ออ่านหลายคอลัมน์
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // ถ้าเจอข้อมูล (Login ผ่าน)
                        {
                            // 1. เก็บ ID ผู้ใช้เข้า GlobalVariables (ตามโค้ดเดิมของคุณ)
                            GlobalVariables.CurrentUserID = Convert.ToInt32(reader["user_id"]);

                            // 2. --- จุดสำคัญ: เก็บชื่อ Username เข้าสู่ Session ---
                            UserSession.UserName = reader["username"].ToString();

                            // เข้าสู่ระบบสำเร็จ -> ไปหน้า Dashboard/สินค้า
                            Page1_form form3 = new Page1_form();
                            form3.Show();

                            this.Hide(); // ใช้ Hide แทน Close เพื่อไม่ให้โปรแกรมปิดทั้งหมด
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
        // =========================================================
        // 2. ปุ่มย้อนกลับไปหน้าเลือก Login/Register
        // =========================================================
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                LoginForm targetForm = new LoginForm();
                targetForm.Show();
                this.Close(); // ปิดหน้านี้ทิ้ง
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเปิดหน้า LoginForm ได้: " + ex.Message);
            }
        }

        // =========================================================
        // 3. ลิงก์สำหรับ Admin Login (เด้งหน้าต่างกรอกรหัส)
        // =========================================================
        private void linkAdminLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // สร้างหน้าต่างกรอกรหัส
            Form_AdminKeyInput keyInputForm = new Form_AdminKeyInput();

            // สั่งให้เด้งขึ้นมาแบบ Dialog (ล็อกหน้าจอหลัง)
            // ถ้าใส่รหัสถูก หน้าต่างนั้นจะส่งค่า DialogResult.OK กลับมา
            if (keyInputForm.ShowDialog() == DialogResult.OK)
            {
                // ซ่อนหน้า Login ลูกค้า
                this.Hide();

                // เปิดหน้า Dashboard ของ Admin
                Admin_Dashboard dashboard = new Admin_Dashboard("System Admin");
                dashboard.Show();

                // หมายเหตุ: หน้า login_form1 จะซ่อนอยู่ข้างหลัง 
                // คุณอาจจะเขียนโค้ดเพิ่มใน Admin_Dashboard ตอนปิดให้มาปิดหน้านี้ด้วยก็ได้
            }
        }

        // =========================================================
        // 4. ลิงก์ลืมรหัสผ่าน
        // =========================================================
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