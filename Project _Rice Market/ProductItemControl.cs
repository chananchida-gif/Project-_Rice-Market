using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace Project__Rice_Market
{
    public delegate void ProductClickedEventHandler(object sender, int productId);

    public partial class ProductItemControl : UserControl
    {
        private int _productId;
        private decimal _productPrice;
        private ricedatabase _db = new ricedatabase();

        // Event สำหรับส่งสัญญาณไปหน้าหลัก (Page1_form)
        public event EventHandler<int> BuyNowClicked;
        public event ProductClickedEventHandler ProductClicked;

        public ProductItemControl()
        {
            InitializeComponent();
            AttachClickEvents();
        }

        public void LoadProductData(DataRow row)
        {
            try
            {
                this._productId = Convert.ToInt32(row["product_id"]);
                this._productPrice = Convert.ToDecimal(row["price"]);

                if (lblProductName != null) lblProductName.Text = row["product_name"].ToString();
                if (lblPrice != null) lblPrice.Text = $"ราคา: {this._productPrice:N2} บาท";

                int stockQty = Convert.ToInt32(row["stock_quantity"]);
                if (lblStock != null) lblStock.Text = $"คงเหลือ: {stockQty} ชิ้น";

                bool isAvailable = stockQty > 0;
                if (btnBuyNow != null)
                {
                    btnBuyNow.Enabled = isAvailable;
                    btnBuyNow.Text = isAvailable ? "ซื้อสินค้า" : "หมด";
                    btnBuyNow.BackColor = isAvailable ? Color.ForestGreen : Color.Gray;
                }
                if (btnAddToCart != null) btnAddToCart.Enabled = isAvailable;

                // จัดการโหลดรูปภาพ
                string rawPath = row["image_path"]?.ToString().Replace("\"", "").Trim() ?? "";
                if (picProduct != null && !string.IsNullOrEmpty(rawPath))
                {
                    string finalPath = Path.IsPathRooted(rawPath) ? rawPath : Path.Combine(Application.StartupPath, "ProductImages", rawPath);
                    if (File.Exists(finalPath))
                    {
                        using (var stream = new FileStream(finalPath, FileMode.Open, FileAccess.Read))
                        {
                            picProduct.Image = new Bitmap(Image.FromStream(stream));
                        }
                        picProduct.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Error: " + ex.Message); }
        }

        // =====================================================================
        // จุดที่ต้องตรวจสอบ: ฟังก์ชันคลิกปุ่ม "ซื้อสินค้า"
        // =====================================================================
        private void BtnBuyNow_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบการ Login
            if (GlobalVariables.CurrentUserID == 0)
            {
                MessageBox.Show("กรุณาเข้าสู่ระบบก่อนทำการซื้อสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ส่งสัญญาณออกไปที่หน้าหลัก (Invoke Event)
            // หมายเหตุ: หน้า Page1_form จะเป็นคนรับสัญญาณนี้และเปิดหน้า Page_Checkout(pid) ให้เอง
            if (BuyNowClicked != null)
            {
                BuyNowClicked.Invoke(this, this._productId);
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (GlobalVariables.CurrentUserID == 0)
            {
                MessageBox.Show("กรุณาเข้าสู่ระบบก่อนทำการเพิ่มสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_db.AddToCart(GlobalVariables.CurrentUserID, _productId, 1))
            {
                MessageBox.Show($"{lblProductName.Text} ถูกเพิ่มลงตะกร้าแล้ว!", "สำเร็จ");
            }
        }

        private void AttachClickEvents()
        {
            this.Click += ProductItemControl_Click;
            if (picProduct != null) picProduct.Click += ProductItemControl_Click;
            if (lblProductName != null) lblProductName.Click += ProductItemControl_Click;
            if (lblPrice != null) lblPrice.Click += ProductItemControl_Click;
        }

        private void ProductItemControl_Click(object sender, EventArgs e)
        {
            ProductClicked?.Invoke(this, _productId);
        }
    }
}