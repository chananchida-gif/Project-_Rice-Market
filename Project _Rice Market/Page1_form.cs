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
using System.Diagnostics;
using System.IO;
namespace Project__Rice_Market
{
    public partial class Page1_form : Form
    {
        private ricedatabase db = new ricedatabase();
        private List<Image> adImages = new List<Image>();
        private int currentAdIndex = 0;
        private System.Windows.Forms.Timer adTimer;
        private Form currentChildForm = null;

        public Page1_form()
        {
            InitializeComponent();
            this.Load += new EventHandler(Page1_form_Load);

            // ตั้งค่า Ad Timer
            adTimer = new System.Windows.Forms.Timer();
            adTimer.Interval = 5000; // เปลี่ยนรูปทุก 5 วินาที
            adTimer.Tick += adTimer_Tick;
        }

        private void Page1_form_Load(object sender, EventArgs e)
        {
            LoadInitialAdImages(); // ดึงรูปโปรโมชั่นจากฐานข้อมูล
            LoadInitialContent();  // โหลดสินค้าและประวัติ
        }

        // =================================================================================
        // ⭐️ ส่วนระบบโฆษณา (ดึงข้อมูลจริงจากตาราง promotions) ⭐️
        // =================================================================================

        private void LoadInitialAdImages()
        {
            adImages.Clear(); // ล้างข้อมูลเก่า

            // SQL: ดึงเฉพาะโปรโมชั่นที่เปิดใช้งาน (is_active=1) และมีที่อยู่รูปภาพ
            string sql = "SELECT image_ad_path FROM promotions WHERE is_active = 1 AND image_ad_path != ''";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fileName = reader["image_ad_path"].ToString();
                            // ระบุ Path โฟลเดอร์ที่เก็บรูป (ต้องตรงกับตอนบันทึกในหน้า SetPromotion)
                            string fullPath = Path.Combine(Application.StartupPath, "PromotionImages", fileName);

                            if (File.Exists(fullPath))
                            {
                                // โหลดรูปภาพโดยใช้ FileStream เพื่อป้องกันการล็อคไฟล์
                                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                                {
                                    adImages.Add(Image.FromStream(fs));
                                }
                            }
                        }
                    }

                    // หากในฐานข้อมูลไม่มีรูปเลย ให้สร้างรูปพื้นหลังสีเขียวจางๆ กันพัง
                    if (adImages.Count == 0)
                    {
                        Bitmap emptyBmp = new Bitmap(800, 250);
                        using (Graphics g = Graphics.FromImage(emptyBmp)) { g.Clear(Color.FromArgb(245, 235, 210)); }
                        adImages.Add(emptyBmp);
                    }
                }
                catch (Exception ex) { Debug.WriteLine("Error Loading Ads: " + ex.Message); }
                finally { db.CloseConnection(); }
            }

            // เริ่มทำงานสไลด์โฆษณา
            InitializeAdSlider();
        }

        private void InitializeAdSlider()
        {
            if (adImages.Count > 0)
            {
                currentAdIndex = 0;
                ShowCurrentAd();
                if (adImages.Count > 1) adTimer.Start(); // ถ้ามีรูปเดียวไม่ต้องสไลด์
            }
        }

        private void adTimer_Tick(object sender, EventArgs e)
        {
            if (adImages.Count > 1)
            {
                currentAdIndex = (currentAdIndex + 1) % adImages.Count;
                ShowCurrentAd();
            }
        }

        private void ShowCurrentAd()
        {
            if (adImages.Count > 0 && pictureBox8 != null)
            {
                // ตรวจสอบ Index ป้องกัน Error
                if (currentAdIndex >= adImages.Count) currentAdIndex = 0;

                pictureBox8.Image = adImages[currentAdIndex];
                pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // =================================================================================
        // ส่วนการจัดการ Layout และ เนื้อหาอื่นๆ (คงเดิม)
        // =================================================================================

        private void LoadInitialContent()
        {
            ToggleMainLayoutVisibility(true);

            // ลบ Form ย่อยที่ค้างอยู่
            var childForms = panelmain.Controls.Cast<Control>().Where(c => c is Form).ToList();
            foreach (Control c in childForms) { panelmain.Controls.Remove(c); c.Dispose(); }

            panelProductList.BringToFront();

            // โหลดสินค้า
            button1_Click(null, EventArgs.Empty);
            LoadOrderHistory(GlobalVariables.CurrentUserID);
        }

        // ในไฟล์ Page1_form.cs
        private void LoadOrderHistory(int userId)
        {
            DataTable orderData = db.LoadOrderHistory(userId);
            panelOrderContainer.Controls.Clear();

            foreach (DataRow row in orderData.Rows)
            {
                // สร้างแถวออเดอร์และส่ง row ข้อมูลออเดอร์เข้าไป
                OrderHistoryItem item = new OrderHistoryItem(row);
                item.Dock = DockStyle.Top;
                panelOrderContainer.Controls.Add(item);
                item.BringToFront();
            }
        }

        // ไฟล์ Page1_form.cs

        private void DisplayProducts(DataTable productsData, Panel targetPanel)
        {
            if (targetPanel is FlowLayoutPanel flowPanel)
            {
                flowPanel.Controls.Clear();
                foreach (DataRow row in productsData.Rows)
                {
                    ProductItemControl item = new ProductItemControl();
                    item.LoadProductData(row);

                    // ⭐️⭐️ ต้องมีบรรทัดนี้ เพื่อรอฟังการกดปุ่มจากในกล่องสินค้า ⭐️⭐️
                    item.BuyNowClicked += (sender, pid) =>
                    {
                        // เมื่อได้รับสัญญาณ ให้สั่งสลับหน้าไปที่ Checkout ทันที
                        // พร้อมส่งเลข ID สินค้าไปให้หน้า Checkout โชว์แค่ชิ้นเดียว
                        if (this is Page1_form main)
                        {
                            main.SwitchToForm(new Page_Checkout(pid));
                        }
                        else
                        {
                            // หากอยู่ในหน้าย่อย (Page_Plant ฯลฯ) ให้เรียกผ่านหน้าหลัก
                            // หรือเรียกฟังก์ชันที่ใช้เปลี่ยนหน้าในโปรเจกต์ของคุณ
                        }
                    };

                    item.ProductClicked += (sender, pid) => { /* โค้ดดูรายละเอียด */ };
                    flowPanel.Controls.Add(item);
                }
            }
        }

        private void ToggleMainLayoutVisibility(bool showHome)
        {
            if (this.advert != null) this.advert.Visible = showHome;
            if (this.panelOrderContainer != null) this.panelOrderContainer.Visible = showHome;
            if (this.panelProductList != null) this.panelProductList.Visible = showHome;
            if (this.label1 != null) this.label1.Visible = showHome;
            button1.Visible = button2.Visible = button3.Visible = showHome;
        }

        public void SwitchToForm(Form newForm) { LoadFormIntoPanel(newForm, panelmain); }

        private void LoadFormIntoPanel(Form formToLoad, Panel targetPanel)
        {
            ToggleMainLayoutVisibility(false);
            var forms = targetPanel.Controls.Cast<Control>().Where(c => c is Form).ToList();
            foreach (Control c in forms) { targetPanel.Controls.Remove(c); c.Dispose(); }

            // ⭐️ สำคัญ: บันทึกหน้าย่อยที่เพิ่งเปิดไว้ในตัวแปร
            currentChildForm = formToLoad;

            formToLoad.TopLevel = false;
            formToLoad.FormBorderStyle = FormBorderStyle.None;
            formToLoad.Dock = DockStyle.Fill;
            targetPanel.Controls.Add(formToLoad);
            formToLoad.BringToFront();
            formToLoad.Show();
        }
        public void ShowHome() { LoadInitialContent(); }

        // --- ปุ่ม Filter ต่างๆ ---
        private void button1_Click(object sender, EventArgs e) { DisplayProducts(db.GetForYouProducts(GlobalVariables.CurrentUserID), panelProductList); }
        private void button2_Click(object sender, EventArgs e) { DisplayProducts(db.GetNewProducts(30), panelProductList); }
        private void button3_Click(object sender, EventArgs e) { DisplayProducts(db.GetTrendingProducts(), panelProductList); }

        // --- ปุ่มทางลัดเมนูหลัก ---
        public void pictureBox2_Click(object sender, EventArgs e)
        {
            currentChildForm = null; // ล้างค่าหน้าย่อย
            LoadInitialContent();
        }
        public void pictureBox4_Click(object sender, EventArgs e) { SwitchToForm(new Page_Cart()); }
        public void butConsume_Click(object sender, EventArgs e) { SwitchToForm(new Page_Consume()); }
        public void butPlant_Click(object sender, EventArgs e) { SwitchToForm(new Page_Plant()); }
        public void butProduct_Click(object sender, EventArgs e) { SwitchToForm(new Page_Product()); }
        public void butProfile_Click(object sender, EventArgs e) { SwitchToForm(new Page_Profile()); }

        private void butLogout_Click(object sender, EventArgs e)
        {
            GlobalVariables.CurrentUserID = 0;
            this.Hide();
            new login_form1().Show();
        }

        private void Page1_form_FormClosed(object sender, FormClosedEventArgs e) { Application.Exit(); }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // ดึงชื่อที่เพิ่งบันทึกตอน Login มาใช้
            string currentLoginUser = UserSession.UserName;
            string targetUser = "admin";

            if (string.IsNullOrEmpty(currentLoginUser))
            {
                MessageBox.Show("กรุณาล็อกอินก่อน"); return;
            }

            // เปิดหน้าแชทส่งชื่อ Username เข้าไป
            Form_Chat chat = new Form_Chat(currentLoginUser, targetUser);
            chat.Show();
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadSearchProducts(string keyword)
        {
            // --- จุดที่ต้องแก้ 1: เปลี่ยน panel1 เป็นชื่อ Panel ที่ใช้โชว์สินค้าจริงๆ ---
            // ห้ามสั่งล้างหน้าจอหลัก (panel1) เพราะจะทำให้ช่องพิมพ์หาย
            // สมมติพื้นที่โชว์สินค้าของคุณชื่อ panelProductList
            if (panelProductList != null)
            {
                // เราไม่ต้องสั่ง Clear ตรงนี้ก็ได้ เพราะในฟังก์ชัน DisplayProducts จะมีสั่ง Clear ให้อยู่แล้ว
            }

            if (db.OpenConnection())
            {
                try
                {
                    string sql = "SELECT * FROM products WHERE product_name LIKE @key OR description LIKE @key";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // --- จุดที่ต้องแก้ 2: เรียกใช้ฟังก์ชันแสดงสินค้าที่คุณเขียนไว้แล้ว ---
                    // แทนที่การวนลูป foreach ว่างๆ ด้วยการเรียก DisplayProducts
                    // วิธีนี้จะทำให้สินค้าที่ค้นหาเจอ แสดงผลเป็นกล่องๆ สวยงามเหมือนหน้าแรก
                    DisplayProducts(dt, panelProductList);
                }
                catch (Exception ex) { MessageBox.Show("ค้นหาผิดพลาด: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ExecuteSearch(textBox_search.Text.Trim());
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            // เรียกฟังก์ชันค้นหา โดยส่งข้อความจากช่องพิมพ์ไป
            ExecuteSearch(textBox_search.Text.Trim());
        }
        // --- เพิ่มฟังก์ชันนี้เข้าไปในไฟล์ Page1_form.cs ---
        private void ExecuteSearch(string keyword)
        {
            // 1. ตรวจสอบว่ามีหน้าย่อยเปิดอยู่ใน panelmain หรือไม่
            if (currentChildForm != null && !currentChildForm.IsDisposed && currentChildForm.Visible)
            {
                // ⭐️ ส่งต่อคำค้นหาไปให้หน้าย่อยที่กำลังเปิดอยู่
                if (currentChildForm is Page_Consume f1) f1.SearchData(keyword);
                else if (currentChildForm is Page_Plant f2) f2.SearchData(keyword);
                else if (currentChildForm is Page_Product f3) f3.SearchData(keyword);
            }
            else
            {
                // 2. ถ้าอยู่หน้าโฮมปกติ (ไม่ได้เปิดหน้าหมวดหมู่) ให้ค้นหาแบบปกติ
                if (db.OpenConnection())
                {
                    try
                    {
                        string sql = "SELECT * FROM products WHERE product_name LIKE @key OR description LIKE @key";
                        MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                        cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        // แสดงในหน้าโฮม (panelProductList)
                        DisplayProducts(dt, panelProductList);
                    }
                    finally { db.CloseConnection(); }
                }
            }
        }
        // เพิ่มไว้ด้านบน Class ใกล้ๆ ตัวแปร db
        private Form currentActiveForm = null;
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