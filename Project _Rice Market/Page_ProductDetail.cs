using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Project__Rice_Market
{
    public partial class Page_ProductDetail : Form
    {
        private int _productId;
        private ricedatabase db = new ricedatabase();

        public Page_ProductDetail()
        {
            InitializeComponent();
        }

        public Page_ProductDetail(int productId)
        {
            InitializeComponent();
            this._productId = productId;
            this.Load += Page_ProductDetail_Load;
        }

        private void Page_ProductDetail_Load(object sender, EventArgs e)
        {
            // ผูก Event ปุ่มกด
            btnAddToCart.Click -= btnAddToCart_Click;
            btnAddToCart.Click += btnAddToCart_Click;
            btnBuyNow.Click -= btnBuyNow_Click;
            btnBuyNow.Click += btnBuyNow_Click;

            LoadProductDetails(_productId);
            LoadRelatedProducts(_productId);

            // ⭐️ เรียกใช้ฟังก์ชันโหลดรีวิวสินค้า ⭐️
            LoadProductReviews(_productId);
        }

        // ====================================================================
        // 1. โหลดรายละเอียดสินค้าหลัก
        // ====================================================================
        private void LoadProductDetails(int id)
        {
            string query = "SELECT product_name, description, price, stock_quantity, image_path FROM products WHERE product_id = @id";

            try
            {
                if (db.OpenConnection())
                {
                    MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblProductName.Text = reader["product_name"].ToString();
                            lblProductPrice.Text = Convert.ToDecimal(reader["price"]).ToString("N2") + " บาท";

                            int stock = Convert.ToInt32(reader["stock_quantity"]);
                            lblProductStock.Text = stock.ToString() + " ชิ้น";

                            txtProductDescription.Text = reader["description"].ToString();

                            string rawPath = reader["image_path"].ToString().Replace("\"", "").Trim();
                            if (!string.IsNullOrEmpty(rawPath))
                            {
                                string fullPath = Path.IsPathRooted(rawPath) ? rawPath : Path.Combine(Application.StartupPath, "ProductImages", rawPath);

                                if (File.Exists(fullPath))
                                {
                                    using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                                    {
                                        pbProductImage.Image = new Bitmap(Image.FromStream(stream));
                                    }
                                    pbProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }

                            bool hasStock = stock > 0;
                            btnBuyNow.Enabled = hasStock;
                            btnAddToCart.Enabled = hasStock;
                            btnBuyNow.Text = hasStock ? "ซื้อเลย" : "สินค้าหมด";
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            finally { db.CloseConnection(); }
        }

        // ====================================================================
        // 2. โหลดสินค้าทั้งหมดในหมวด "ข้าวบรรจุภัณฑ์" มาแสดงด้านล่าง
        // ====================================================================
        private void LoadRelatedProducts(int currentProductId)
        {
            if (flowLayoutPanelRelated == null) return;
            flowLayoutPanelRelated.Controls.Clear();

            string query = @"
                SELECT p.*, c.category_name 
                FROM products p
                JOIN product_categories c ON p.category_id = c.category_id
                WHERE c.main_group = 'ข้าวบรรจุภัณฑ์' 
                AND p.product_id != @id 
                AND p.stock_quantity > 0 
                AND p.is_deleted = 0";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
                    cmd.Parameters.AddWithValue("@id", currentProductId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        ProductItemControl item = new ProductItemControl();
                        item.LoadProductData(row);
                        item.Size = new Size(200, 280);
                        item.Margin = new Padding(10);

                        item.ProductClicked += (sender, nextProductId) => {
                            Page1_form mainForm = Application.OpenForms.OfType<Page1_form>().FirstOrDefault();
                            if (mainForm != null)
                            {
                                Page_ProductDetail nextDetailForm = new Page_ProductDetail(nextProductId);
                                mainForm.SwitchToForm(nextDetailForm);
                            }
                        };
                        flowLayoutPanelRelated.Controls.Add(item);
                    }

                    if (dt.Rows.Count == 0)
                    {
                        Label lblEmpty = new Label { Text = "ไม่มีสินค้าอื่นในหมวดหมู่นี้", AutoSize = true, ForeColor = Color.Gray, Margin = new Padding(20) };
                        flowLayoutPanelRelated.Controls.Add(lblEmpty);
                    }
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // ====================================================================
        // ⭐️ 3. ฟังก์ชันโหลดการรีวิวสินค้าลงใน flowLayoutPanel1 ⭐️
        // ====================================================================
        private void LoadProductReviews(int productId)
        {
            flowLayoutPanel1.Controls.Clear();

            if (db.OpenConnection())
            {
                try
                {
                    // ดึงข้อมูลรีวิว JOIN กับตาราง users เพื่อเอาชื่อคนรีวิวมาด้วย
                    string sql = @"SELECT r.rating, r.comment, r.review_date, u.username 
                                   FROM reviews r 
                                   JOIN users u ON r.user_id = u.user_id 
                                   WHERE r.product_id = @pid 
                                   ORDER BY r.review_date DESC";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@pid", productId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        Label lblEmpty = new Label { Text = "ยังไม่มีรีวิวสำหรับสินค้านี้", AutoSize = true, ForeColor = Color.Gray, Margin = new Padding(20) };
                        flowLayoutPanel1.Controls.Add(lblEmpty);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        Panel pnlReview = new Panel
                        {
                            Size = new Size(flowLayoutPanel1.Width - 40, 100),
                            BackColor = Color.White,
                            Margin = new Padding(5, 5, 5, 10),
                            Padding = new Padding(10)
                        };

                        int score = Convert.ToInt32(row["rating"]);
                        string starIcons = new string('⭐', score);
                        Label lblStars = new Label { Text = starIcons, ForeColor = Color.Orange, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, 10) };

                        string userDate = $"{row["username"]} | {Convert.ToDateTime(row["review_date"]):dd/MM/yyyy}";
                        Label lblUser = new Label { Text = userDate, ForeColor = Color.DimGray, AutoSize = true, Font = new Font("Segoe UI", 8), Location = new Point(10, 32) };

                        Label lblComment = new Label { Text = row["comment"].ToString(), AutoSize = false, Size = new Size(pnlReview.Width - 20, 45), Font = new Font("Leelawadee UI", 9), Location = new Point(10, 50) };

                        pnlReview.Controls.Add(lblStars);
                        pnlReview.Controls.Add(lblUser);
                        pnlReview.Controls.Add(lblComment);
                        flowLayoutPanel1.Controls.Add(pnlReview);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error Load Reviews: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // ====================================================================
        // 4. ปุ่มการกระทำ (ซื้อ/ตะกร้า)
        // ====================================================================
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (GlobalVariables.CurrentUserID == 0) { MessageBox.Show("กรุณาเข้าสู่ระบบก่อน"); return; }
            if (db.AddToCart(GlobalVariables.CurrentUserID, _productId, 1))
                MessageBox.Show("เพิ่มลงตะกร้าแล้ว!");
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            if (GlobalVariables.CurrentUserID == 0) { MessageBox.Show("กรุณาเข้าสู่ระบบก่อน"); return; }
            if (db.AddToCart(GlobalVariables.CurrentUserID, _productId, 1))
            {
                decimal total = db.GetCartTotal(GlobalVariables.CurrentUserID);
                Page_Checkout checkout = new Page_Checkout(total);

                Page1_form mainForm = Application.OpenForms.OfType<Page1_form>().FirstOrDefault();
                if (mainForm != null) mainForm.SwitchToForm(checkout);
                else checkout.ShowDialog();
            }
        }
    }
}