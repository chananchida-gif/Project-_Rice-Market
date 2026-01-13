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

         
            adTimer = new System.Windows.Forms.Timer();
            adTimer.Interval = 5000; 
            adTimer.Tick += adTimer_Tick;
        }

        private void Page1_form_Load(object sender, EventArgs e)
        {
            LoadInitialAdImages();
            LoadInitialContent(); 
        }

        //
        private void LoadInitialAdImages()
        {
            adImages.Clear(); // ล้างข้อมูลเก่า

         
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
                           
                            string fullPath = Path.Combine(Application.StartupPath, "PromotionImages", fileName);

                            if (File.Exists(fullPath))
                            {
                                
                                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                                {
                                    adImages.Add(Image.FromStream(fs));
                                }
                            }
                        }
                    }

                    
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

            
            InitializeAdSlider();
        }

        private void InitializeAdSlider()
        {
            if (adImages.Count > 0)
            {
                currentAdIndex = 0;
                ShowCurrentAd();
                if (adImages.Count > 1) adTimer.Start(); 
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
               
                if (currentAdIndex >= adImages.Count) currentAdIndex = 0;

                pictureBox8.Image = adImages[currentAdIndex];
                pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        
        //
        //
        private void LoadInitialContent()
        {
            ToggleMainLayoutVisibility(true);

          
            var childForms = panelmain.Controls.Cast<Control>().Where(c => c is Form).ToList();
            foreach (Control c in childForms) { panelmain.Controls.Remove(c); c.Dispose(); }

            panelProductList.BringToFront();

          
            button1_Click(null, EventArgs.Empty);
            LoadOrderHistory(GlobalVariables.CurrentUserID);
        }

        
        private void LoadOrderHistory(int userId)
        {
            DataTable orderData = db.LoadOrderHistory(userId);
            panelOrderContainer.Controls.Clear();

            foreach (DataRow row in orderData.Rows)
            {
                
                OrderHistoryItem item = new OrderHistoryItem(row);
                item.Dock = DockStyle.Top;
                panelOrderContainer.Controls.Add(item);
                item.BringToFront();
            }
        }

        //
        private void DisplayProducts(DataTable productsData, Panel targetPanel)
        {
            if (targetPanel is FlowLayoutPanel flowPanel)
            {
                flowPanel.Controls.Clear();
                foreach (DataRow row in productsData.Rows)
                {
                    ProductItemControl item = new ProductItemControl();
                    item.LoadProductData(row);

                    
                    item.BuyNowClicked += (sender, pid) =>
                    {
                        
                        if (this is Page1_form main)
                        {
                            main.SwitchToForm(new Page_Checkout(pid));
                        }
                        else
                        {
                            
                        }
                    };

                    item.ProductClicked += (sender, pid) => {  };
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

            
            currentChildForm = formToLoad;

            formToLoad.TopLevel = false;
            formToLoad.FormBorderStyle = FormBorderStyle.None;
            formToLoad.Dock = DockStyle.Fill;
            targetPanel.Controls.Add(formToLoad);
            formToLoad.BringToFront();
            formToLoad.Show();
        }
        public void ShowHome() { LoadInitialContent(); }

        
        private void button1_Click(object sender, EventArgs e) { DisplayProducts(db.GetForYouProducts(GlobalVariables.CurrentUserID), panelProductList); }
        private void button2_Click(object sender, EventArgs e) { DisplayProducts(db.GetNewProducts(30), panelProductList); }
        private void button3_Click(object sender, EventArgs e) { DisplayProducts(db.GetTrendingProducts(), panelProductList); }

    
        public void pictureBox2_Click(object sender, EventArgs e)
        {
            currentChildForm = null; 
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
            
            if (panelProductList != null)
            {
                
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
            
            ExecuteSearch(textBox_search.Text.Trim());
        }
        
        private void ExecuteSearch(string keyword)
        {
            
            if (currentChildForm != null && !currentChildForm.IsDisposed && currentChildForm.Visible)
            {
                
                if (currentChildForm is Page_Consume f1) f1.SearchData(keyword);
                else if (currentChildForm is Page_Plant f2) f2.SearchData(keyword);
                else if (currentChildForm is Page_Product f3) f3.SearchData(keyword);
            }
            else
            {
                
                if (db.OpenConnection())
                {
                    try
                    {
                        string sql = "SELECT * FROM products WHERE product_name LIKE @key OR description LIKE @key";
                        MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                        cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                       
                        DisplayProducts(dt, panelProductList);
                    }
                    finally { db.CloseConnection(); }
                }
            }
        }
        
        private Form currentActiveForm = null;
        
        private void btnChat_Click(object sender, EventArgs e)
        {
            string myName = UserSession.UserName; 
            string target = "admin"; 

            Form_Chat chat = new Form_Chat(myName, target);
            chat.Show();
        }
    }
}