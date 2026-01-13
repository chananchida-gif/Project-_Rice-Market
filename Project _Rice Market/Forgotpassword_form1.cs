using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Project__Rice_Market;
using System.Windows.Forms;

namespace Project__Rice_Market
{
    public partial class Forgotpassword_form1 : Form
    {
        private ricedatabase db = new ricedatabase();

        public Forgotpassword_form1()
        {
            InitializeComponent();
        }

        private void Forgotpassword_form1_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void email_forgot_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = email_forgot.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("กรุณากรอกอีเมลที่ใช้สมัครสมาชิก", "ข้อมูลไม่ครบถ้วน");
                return;
            }

            if (db.OpenConnection())
            {
                try
                {
                    // 1. ตรวจสอบว่าอีเมลมีอยู่ในระบบหรือไม่ (และดึง user_id ออกมา)
                    string checkEmailQuery = "SELECT user_id FROM customers WHERE email = @email";

                    MySqlCommand checkCmd = new MySqlCommand(checkEmailQuery, db.GetConnection());
                    checkCmd.Parameters.AddWithValue("@email", email);

                    object userIdResult = checkCmd.ExecuteScalar();

                    if (userIdResult != null)
                    {
                        // --- พบอีเมลในระบบ ---
                        int userId = Convert.ToInt32(userIdResult);

                        MessageBox.Show("ตรวจสอบสำเร็จ! กรุณาตั้งรหัสผ่านใหม่", "สำเร็จ");

                        // 2. เปิดหน้า Forgotpassword_form2 พร้อมส่ง userId ไปด้วย
                        // (ไม่ต้องสร้าง Token หรืออัปเดตลงฐานข้อมูลแล้ว)
                        Forgotpassword_form2 form2 = new Forgotpassword_form2(userId);
                        form2.Show();

                        // ซ่อนหน้าปัจจุบัน
                        this.Hide();
                    }
                    else
                    {
                        // --- ไม่พบอีเมล ---
                        MessageBox.Show("ไม่พบอีเมลนี้ในระบบ กรุณาตรวจสอบอีกครั้ง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการดำเนินการ: " + ex.Message, "ข้อผิดพลาด");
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
                login_form1 loginPage = new login_form1();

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