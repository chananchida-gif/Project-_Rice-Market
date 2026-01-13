using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Page_Profile : Form
    {
        private ricedatabase db = new ricedatabase();
        private int CurrentUserID => GlobalVariables.CurrentUserID;
        private string tempNewImagePath = ""; // สำหรับเก็บพาธรูปใหม่ที่เลือก
        private string currentImageInDb = ""; // สำหรับเก็บชื่อรูปเดิมจาก DB

        public Page_Profile()
        {
            InitializeComponent();
            this.Load += Page_Profile_Load;

            // ⭐️ ป้องกันปุ่มกดไม่ได้: ผูก Event ตรงนี้เลยถ้าในหน้า Design ลืมผูก
            btnUsePoints.Click += (s, e) => LoadOrdersByCondition("PAYMENT");
            btnShipping.Click += (s, e) => LoadOrdersByCondition("SHIPPED");
            btnPending.Click += (s, e) => LoadOrdersByCondition("REVIEW");
        }

        private void Page_Profile_Load(object sender, EventArgs e)
        {
            if (CurrentUserID == 0) { MessageBox.Show("กรุณาเข้าสู่ระบบ"); this.Close(); return; }

            SetEditingMode(false); // เริ่มต้นโหมด "อ่านอย่างเดียว"
            LoadUserProfile();
            LoadOrdersByCondition("PAYMENT");
        }

        // =========================================================
        // 1. ฟังก์ชันเปิด/ปิด โหมดการแก้ไข (เปลี่ยนสีและสถานะช่องกรอก)
        // =========================================================
        private void SetEditingMode(bool canEdit)
        {
            // ปรับสถานะการพิมพ์
            txtFirstName.ReadOnly = !canEdit;
            txtLastName.ReadOnly = !canEdit;
            txtEmail.ReadOnly = !canEdit;
            txtPhoneNumber.ReadOnly = !canEdit;
            txtAddress.ReadOnly = !canEdit;

            // ปรับสีพื้นหลัง (canEdit=ขาว, !canEdit=เทา)
            Color bgColor = canEdit ? Color.White : SystemColors.Control;
            txtFirstName.BackColor = bgColor;
            txtLastName.BackColor = bgColor;
            txtEmail.BackColor = bgColor;
            txtPhoneNumber.BackColor = bgColor;
            txtAddress.BackColor = bgColor;

            // ปุ่มบันทึกจะกดได้เฉพาะตอนอยู่ในโหมดแก้ไขเท่านั้น
            btnSaveProfile.Enabled = canEdit;
        }

        // =========================================================
        // 2. ดึงข้อมูลมาโชว์
        // =========================================================
        private void LoadUserProfile()
        {
            string sql = @"SELECT u.username, u.password, c.first_name, c.last_name, c.email, c.phone_number, c.profile_image,
                           (SELECT address_detail FROM shipping_addresses s WHERE s.customer_id = c.customer_id AND is_default = 1 LIMIT 1) AS address
                           FROM users u JOIN customers c ON u.user_id = c.user_id WHERE u.user_id = @userId";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@userId", CurrentUserID);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblUsername.Text =  r["username"].ToString();
                            txtPasswordDisplay.Text = r["password"].ToString();
                            txtFirstName.Text = r["first_name"]?.ToString();
                            txtLastName.Text = r["last_name"]?.ToString();
                            txtEmail.Text = r["email"]?.ToString();
                            txtPhoneNumber.Text = r["phone_number"]?.ToString();
                            txtAddress.Text = r["address"]?.ToString();

                            currentImageInDb = r["profile_image"]?.ToString();
                            LoadProfileImage(currentImageInDb);
                        }
                    }
                }
                finally { db.CloseConnection(); }
            }
        }

        // =========================================================
        // ⭐️ ปุ่ม "เปลี่ยนข้อมูล" (เปิดให้แก้ไขได้)
        // =========================================================
        private void btnChangePassword_Click(object sender, EventArgs e) // คุณใช้ปุ่มเดิมที่ชื่อ btnChangePassword
        {
            SetEditingMode(true);
            txtFirstName.Focus();
            MessageBox.Show("คุณสามารถแก้ไขข้อมูลได้แล้วตอนนี้ เมื่อแก้ไขเสร็จแล้วกรุณากดปุ่ม 'บันทึก'", "โหมดแก้ไข");
        }

        // =========================================================
        // ⭐️ ปุ่ม "บันทึก" (บันทึกลงฐานข้อมูล)
        // =========================================================
        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (db.OpenConnection())
            {
                MySqlTransaction tr = db.GetConnection().BeginTransaction();
                try
                {
                    // ก. จัดการรูปภาพใหม่ (ถ้ามี)
                    string fileNameForDb = currentImageInDb;
                    if (!string.IsNullOrEmpty(tempNewImagePath))
                    {
                        string folder = Path.Combine(Application.StartupPath, "ProfileImages");
                        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                        fileNameForDb = Guid.NewGuid().ToString() + Path.GetExtension(tempNewImagePath);
                        File.Copy(tempNewImagePath, Path.Combine(folder, fileNameForDb), true);
                    }

                    // ข. อัปเดตตาราง customers
                    string sqlCust = @"UPDATE customers SET first_name=@fn, last_name=@ln, email=@em, phone_number=@ph, profile_image=@img 
                                       WHERE user_id=@uid";
                    MySqlCommand cmd1 = new MySqlCommand(sqlCust, db.GetConnection(), tr);
                    cmd1.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                    cmd1.Parameters.AddWithValue("@ph", txtPhoneNumber.Text.Trim());
                    cmd1.Parameters.AddWithValue("@img", fileNameForDb);
                    cmd1.Parameters.AddWithValue("@uid", CurrentUserID);
                    cmd1.ExecuteNonQuery();

                    // ค. จัดการที่อยู่ (ตรวจสอบก่อนว่ามีข้อมูลเดิมใน DB ไหม)
                    string checkAddr = "SELECT COUNT(*) FROM shipping_addresses WHERE customer_id = (SELECT customer_id FROM customers WHERE user_id=@uid)";
                    int addrExists = Convert.ToInt32(new MySqlCommand(checkAddr, db.GetConnection(), tr) { Parameters = { new MySqlParameter("@uid", CurrentUserID) } }.ExecuteScalar());

                    string sqlAddr = addrExists > 0 ?
                        "UPDATE shipping_addresses SET address_detail=@addr WHERE customer_id = (SELECT customer_id FROM customers WHERE user_id=@uid) AND is_default=1" :
                        "INSERT INTO shipping_addresses (customer_id, address_detail, is_default) VALUES ((SELECT customer_id FROM customers WHERE user_id=@uid), @addr, 1)";

                    MySqlCommand cmd2 = new MySqlCommand(sqlAddr, db.GetConnection(), tr);
                    cmd2.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                    cmd2.Parameters.AddWithValue("@uid", CurrentUserID);
                    cmd2.ExecuteNonQuery();

                    tr.Commit();
                    MessageBox.Show("บันทึกการแก้ไขข้อมูลเรียบร้อยแล้ว!", "สำเร็จ");

                    SetEditingMode(false); // กลับไปโหมดอ่านอย่างเดียว
                    tempNewImagePath = "";
                    LoadUserProfile(); // รีเฟรชข้อมูลใหม่
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show("เกิดข้อผิดพลาดในการบันทึก: " + ex.Message);
                }
                finally { db.CloseConnection(); }
            }
        }

        // คลิกที่รูปภาพเพื่อเปลี่ยนรูปใหม่
        private void pbProfileImage_Click(object sender, EventArgs e)
        {
            // แนะนำ: ให้เปลี่ยนรูปได้เฉพาะตอนที่อยู่ในโหมดแก้ไขเท่านั้น
            if (txtFirstName.ReadOnly == false)
            {
                using (OpenFileDialog op = new OpenFileDialog())
                {
                    op.Filter = "Image Files|*.jpg;*.png;*.jpeg";
                    if (op.ShowDialog() == DialogResult.OK)
                    {
                        tempNewImagePath = op.FileName;
                        pbProfileImage.Image = Image.FromFile(tempNewImagePath);
                        pbProfileImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
        }

        private void LoadProfileImage(string fileName)
        {
            pbProfileImage.Image = null;
            if (string.IsNullOrEmpty(fileName)) return;
            string fullPath = Path.Combine(Application.StartupPath, "ProfileImages", fileName);
            if (File.Exists(fullPath))
            {
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    pbProfileImage.Image = Image.FromStream(fs);
                pbProfileImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // =========================================================
        // 3. ส่วน Order History (คงเดิม)
        // =========================================================
        // ค้นหาเฉพาะส่วน LoadOrdersByCondition ใน Page_Profile.cs แล้วแก้ไขตามนี้
        // ในส่วนของฟังก์ชัน LoadOrdersByCondition
        private void LoadOrdersByCondition(string mode)
        {
            flowLayoutPanel1.Controls.Clear();
            string sql = "SELECT * FROM orders WHERE user_id = @uid ";

            if (mode == "PAYMENT")
                sql += " AND (payment_proof_image IS NULL OR payment_proof_image = '') AND status != 'ยกเลิก'";
            else if (mode == "SHIPPED")
                sql += " AND status = 'จัดส่งแล้ว'";
            else if (mode == "REVIEW")
                // ดึงทั้งที่รอรีวิว และที่รีวิวแล้วมาโชว์ เพื่อให้กดใบเสร็จออเดอร์เดิมได้
                sql += " AND (status = 'จัดส่งแล้ว' OR status = 'รีวิวแล้ว')";

            sql += " ORDER BY order_date DESC";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@uid", CurrentUserID);
                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        OrderHistoryItem item = new OrderHistoryItem(row);
                        item.Width = flowLayoutPanel1.Width - 35;

                        if (mode == "PAYMENT")
                        {
                            item.ShowPayButton(true);
                            item.OnPayClick += (s, ev) => {
                                new Form_ShowQRCode(item.OrderId, item.TotalAmount).ShowDialog();
                                LoadOrdersByCondition("PAYMENT");
                            };
                        }
                        else if (mode == "REVIEW")
                        {
                            item.ShowReviewButton(true);
                            item.OnReviewClick += (s, ev) => {
                                Form_ReviewProduct reviewForm = new Form_ReviewProduct(item.OrderId);
                                // เปิดเป็น Pop-up (Dialog) หน้าเดิมจะยังค้างอยู่ข้างหลัง
                                if (reviewForm.ShowDialog() == DialogResult.OK)
                                {
                                    // เมื่อรีวิวสำเร็จ สั่งให้รายการเดิมอัปเดตสถานะทันที ออเดอร์จะไม่หายไป
                                    item.SetAsReviewed();
                                }
                            };
                        }
                        flowLayoutPanel1.Controls.Add(item);
                    }
                }
                finally { db.CloseConnection(); }
            }
        }
        private void btnUsePoints_Click(object sender, EventArgs e) => LoadOrdersByCondition("PAYMENT");
        private void btnShipping_Click(object sender, EventArgs e) => LoadOrdersByCondition("SHIPPED");
        private void btnReceived_Click(object sender, EventArgs e)
        {
            LoadOrdersByCondition("REVIEW");
        }
        private void butLogout_Click(object sender, EventArgs e) { GlobalVariables.CurrentUserID = 0; this.Hide(); new login_form1().Show(); }
        // ในหน้าของลูกค้า (เช่น Page_Profile หรือ Page1_form)
        private void btnChat_Click(object sender, EventArgs e)
        {
            string myName = UserSession.UserName; // ชื่อลูกค้า เช่น "Bai"
            string target = "admin"; // ⭐️ ต้องระบุตรงๆ ว่าจะคุยกับแอดมิน

            Form_Chat chat = new Form_Chat(myName, target);
            chat.Show();
        }
    }



}