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
        private string tempSelectedPath = ""; // เก็บที่อยู่รูปที่เลือกจากเครื่อง

        public login_form2()
        {
            InitializeComponent();
        }

        // ================== [1. ปุ่มเลือกรูปภาพโปรไฟล์] ==================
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
                        // โหลดรูปมาโชว์ (แบบไม่ล็อคไฟล์)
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

        // ================== [2. ปุ่ม Sign Up (บันทึกการสมัคร)] ==================
        private void but2_Click(object sender, EventArgs e)
        {
            // ดึงข้อมูลจากช่องกรอก (แมพตามรูปภาพของคุณ)
            string username = textBox3.Text.Trim();    // ช่อง Username
            string firstName = textBox6.Text.Trim();   // ช่อง First Name
            string phone = textBox2.Text.Trim();       // ช่อง Phone Number
            string password = textBox4.Text.Trim();    // ช่อง Password
            string confirmPass = textBox5.Text.Trim(); // ช่อง Confirm Password
            string email = textBox1.Text.Trim();      // ช่อง Email (ล่างซ้าย)

            // 1. ตรวจสอบความถูกต้องเบื้องต้น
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

            // 2. เริ่มการเชื่อมต่อฐานข้อมูล
            if (db.OpenConnection())
            {
                // ตรวจสอบว่า Username นี้ถูกใช้ไปหรือยัง
                string checkUserSql = "SELECT COUNT(*) FROM users WHERE username = @u";
                MySqlCommand cmdCheck = new MySqlCommand(checkUserSql, db.GetConnection());
                cmdCheck.Parameters.AddWithValue("@u", username);
                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Username นี้มีผู้ใช้งานแล้ว กรุณาใช้ชื่ออื่น");
                    db.CloseConnection();
                    return;
                }

                // เริ่ม Transaction (เพื่อให้บันทึก 2 ตารางพร้อมกันแบบปลอดภัย)
                MySqlTransaction tr = db.GetConnection().BeginTransaction();

                try
                {
                    // จัดการไฟล์รูปภาพ
                    string fileNameInDb = "";
                    if (!string.IsNullOrEmpty(tempSelectedPath))
                    {
                        string folderPath = Path.Combine(Application.StartupPath, "ProfileImages");
                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        fileNameInDb = Guid.NewGuid().ToString() + Path.GetExtension(tempSelectedPath);
                        File.Copy(tempSelectedPath, Path.Combine(folderPath, fileNameInDb), true);
                    }

                    // --- [ขั้นตอนที่ 1: บันทึกลงตาราง users (ตารางแม่)] ---
                    // หมายเหตุ: @p ใช้ค่า password ตรงๆ ไม่ผ่านการ Hash เพื่อไม่ให้รหัสยาว
                    string sqlUser = "INSERT INTO users (username, password, fullname, role) VALUES (@u, @p, @f, 'customer')";
                    MySqlCommand cmdUser = new MySqlCommand(sqlUser, db.GetConnection(), tr);
                    cmdUser.Parameters.AddWithValue("@u", username);
                    cmdUser.Parameters.AddWithValue("@p", password); // เก็บเป็นตัวอักษรปกติ
                    cmdUser.Parameters.AddWithValue("@f", firstName);
                    cmdUser.ExecuteNonQuery();

                    // --- [ขั้นตอนที่ 2: ดึง ID ที่ฐานข้อมูลรันให้อัตโนมัติ] ---
                    long newUserId = cmdUser.LastInsertedId;

                    // --- [ขั้นตอนที่ 3: บันทึกลงตาราง customers (ตารางลูก)] ---
                    // ใช้ @id จากค่าที่ได้ในขั้นตอนที่ 2 เพื่อแก้ปัญหา Foreign Key
                    string sqlCust = @"INSERT INTO customers (user_id, first_name, email, phone_number, profile_image, created_at) 
                                     VALUES (@id, @fn, @em, @ph, @img, NOW())";
                    MySqlCommand cmdCust = new MySqlCommand(sqlCust, db.GetConnection(), tr);
                    cmdCust.Parameters.AddWithValue("@id", newUserId);
                    cmdCust.Parameters.AddWithValue("@fn", firstName);
                    cmdCust.Parameters.AddWithValue("@em", email);
                    cmdCust.Parameters.AddWithValue("@ph", phone);
                    cmdCust.Parameters.AddWithValue("@img", fileNameInDb);
                    cmdCust.ExecuteNonQuery();

                    // ยืนยันการบันทึกทั้งสองตาราง
                    tr.Commit();

                    MessageBox.Show("สมัครสมาชิกสำเร็จ!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    // หากเกิดข้อผิดพลาดให้ยกเลิกสิ่งที่ทำมาทั้งหมดใน Transaction
                    tr.Rollback();
                    MessageBox.Show("เกิดข้อผิดพลาดในการสมัคร: " + ex.Message);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        // ปุ่มปิดฟอร์ม
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // จัดการเมื่อปิดฟอร์ม (ป้องกัน DisconnectedContext Error ในบางกรณี)
        private void login_form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            // หากต้องการให้ปิดโปรแกรมทั้งหมดเมื่อปิดฟอร์มนี้ (ในกรณีที่เป็นหน้าหลัก)
            // Application.Exit(); 
        }
    }
}