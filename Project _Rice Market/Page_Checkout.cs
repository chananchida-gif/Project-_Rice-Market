using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using System.Diagnostics;

namespace Project__Rice_Market
{
    public partial class Page_Checkout : Form
    {
        private readonly ricedatabase db = new ricedatabase();
        // เอา readonly ออกจาก _totalPrice เพื่อให้กำหนดค่าภายหลังได้
        private decimal _totalPrice;
        private readonly List<int> _selectedCartItemIds;
        private decimal _discountValue = 0;
        private int CurrentUserID => GlobalVariables.CurrentUserID;
        private int _singleProductId = 0; // 0 = ตะกร้า, > 0 = ซื้อชิ้นนี้ชิ้นเดียว

        // --- Constructor 1: สำหรับกด "ซื้อสินค้า" (ซื้อชิ้นเดียว) ---
        public Page_Checkout(int productId)
        {
            InitializeComponent();
            this._singleProductId = productId;
            this.FormBorderStyle = FormBorderStyle.None;

            // ดึงราคาและข้อมูลสินค้าเบื้องต้นทันทีเพื่อตั้งค่า _totalPrice
            LoadSingleProductPrice();
        }

        // --- Constructor 2: สำหรับกดจาก "ตะกร้า" (ซื้อหลายชิ้น) ---
        public Page_Checkout(decimal totalPrice, List<int> selectedIds = null)
        {
            InitializeComponent();
            this._totalPrice = totalPrice;
            this._selectedCartItemIds = selectedIds;
            this._singleProductId = 0; // มั่นใจว่าเป็นระบบตะกร้า
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void LoadSingleProductPrice()
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = "SELECT price FROM products WHERE product_id = @pid";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@pid", _singleProductId);
                    object result = cmd.ExecuteScalar();
                    if (result != null) _totalPrice = Convert.ToDecimal(result);
                }
                finally { db.CloseConnection(); }
            }
        }

        private void Page_Checkout_Load(object sender, EventArgs e)
        {
            txtSubTotal.ReadOnly = true;
            txtShippingAddress.ReadOnly = true;
            label2.Text = "รูปการจ่ายเงิน : สแกนคิวอาร์โค้ดเท่านั้น";

            LoadUserAddress();
            LoadCheckoutItems(); // ฟังก์ชันโหลดรายการสินค้า (แก้แล้วด้านล่าง)
            LoadAvailablePromotions();
            CalculateOrderSummary();
        }

        private void LoadUserAddress()
        {
            if (CurrentUserID == 0) return;
            string sql = @"SELECT address_detail FROM shipping_addresses 
                           WHERE customer_id = (SELECT customer_id FROM customers WHERE user_id = @userId) 
                           AND is_default = 1 LIMIT 1";
            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@userId", CurrentUserID);
                    object result = cmd.ExecuteScalar();
                    txtShippingAddress.Text = (result != null && result != DBNull.Value) ? result.ToString() : "กรุณาเพิ่มที่อยู่จัดส่ง...";
                }
                finally { db.CloseConnection(); }
            }
        }

        // ⭐️ แก้ไขฟังก์ชันโหลดสินค้าให้รองรับการซื้อชิ้นเดียว ⭐️
        private void LoadCheckoutItems()
        {
            flowLayoutPanel1.Controls.Clear();
            DataTable dt = new DataTable();

            if (db.OpenConnection())
            {
                try
                {
                    if (_singleProductId > 0)
                    {
                        // --- กรณีซื้อทันที: ดึงข้อมูลจากตาราง products โดยตรง ---
                        string sql = "SELECT product_name, price, 1 as quantity, image_path FROM products WHERE product_id = @pid";
                        MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                        cmd.Parameters.AddWithValue("@pid", _singleProductId);
                        new MySqlDataAdapter(cmd).Fill(dt);
                    }
                    else
                    {
                        // --- กรณีซื้อจากตะกร้า: โค้ดเดิม ---
                        string whereClause = (_selectedCartItemIds != null && _selectedCartItemIds.Count > 0)
                            ? $"WHERE ci.cart_item_id IN ({string.Join(",", _selectedCartItemIds)})"
                            : $"WHERE ci.user_id = {CurrentUserID}";

                        string sql = $@"SELECT p.product_name, p.price, ci.quantity, p.image_path 
                                        FROM cart_items ci JOIN products p ON ci.product_id = p.product_id {whereClause}";
                        new MySqlDataAdapter(sql, db.GetConnection()).Fill(dt);
                    }

                    // วาดรายการสินค้าลง UI
                    foreach (DataRow row in dt.Rows)
                    {
                        Panel pnl = new Panel { Size = new Size(flowLayoutPanel1.Width - 25, 80), BackColor = Color.White, Margin = new Padding(0, 0, 0, 5) };
                        PictureBox pic = new PictureBox { Size = new Size(70, 70), Location = new Point(5, 5), SizeMode = PictureBoxSizeMode.Zoom };
                        string imgP = row["image_path"]?.ToString().Replace("\"", "").Trim() ?? "";
                        if (!string.IsNullOrEmpty(imgP))
                        {
                            string fullP = Path.Combine(Application.StartupPath, "ProductImages", imgP);
                            if (File.Exists(fullP))
                            {
                                using (var s = new FileStream(fullP, FileMode.Open, FileAccess.Read)) pic.Image = Image.FromStream(s);
                            }
                        }
                        Label lbl = new Label { Text = $"{row["product_name"]}\nจำนวน: {row["quantity"]} | รวม: {(Convert.ToDecimal(row["price"]) * Convert.ToInt32(row["quantity"])):N2} บ.", AutoSize = true, Location = new Point(85, 15), Font = new Font("Leelawadee UI", 10) };
                        pnl.Controls.Add(pic); pnl.Controls.Add(lbl);
                        flowLayoutPanel1.Controls.Add(pnl);
                    }
                }
                finally { db.CloseConnection(); }
            }
        }

        private void LoadAvailablePromotions()
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = "";
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = db.GetConnection();

                    if (_singleProductId > 0)
                    {
                        // ⭐️ กรณีซื้อชิ้นเดียว: ดึงเฉพาะโปรโมชั่นที่สินค้าชิ้นนี้เข้าร่วมรายการ ⭐️
                        sql = @"SELECT DISTINCT p.* FROM promotions p
                        JOIN promotion_products pp ON p.promo_id = pp.promo_id
                        WHERE p.is_active = 1 
                        AND pp.product_id = @pid
                        AND CURDATE() BETWEEN p.start_date AND p.end_date 
                        AND p.min_order_amount <= @total";
                        cmd.Parameters.AddWithValue("@pid", _singleProductId);
                    }
                    else
                    {
                        // กรณีซื้อจากตะกร้า: ดึงโปรโมชั่นที่สินค้าตัวใดตัวหนึ่งในตะกร้าเข้าร่วม
                        // (ถ้าคุณมี List _selectedCartItemIds ให้ Join กับ cart_items ด้วย)
                        sql = @"SELECT DISTINCT p.* FROM promotions p
                        JOIN promotion_products pp ON p.promo_id = pp.promo_id
                        JOIN cart_items ci ON pp.product_id = ci.product_id
                        WHERE p.is_active = 1 
                        AND ci.user_id = @uid
                        AND CURDATE() BETWEEN p.start_date AND p.end_date 
                        AND p.min_order_amount <= @total";
                        cmd.Parameters.AddWithValue("@uid", CurrentUserID);
                    }

                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@total", _totalPrice);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // --- ส่วนการแสดงผลใน ComboBox (เหมือนเดิมของคุณ) ---
                    DataTable dDt = dt.Clone();
                    dDt.Columns.Add("DisplayText");
                    DataRow rowHeader = dDt.NewRow();
                    rowHeader["promo_id"] = 0;
                    rowHeader["DisplayText"] = "--- เลือกส่วนลด ---";
                    dDt.Rows.Add(rowHeader);

                    foreach (DataRow r in dt.Rows)
                    {
                        DataRow newR = dDt.NewRow();
                        newR.ItemArray = r.ItemArray;
                        string type = r["discount_type"].ToString().Contains("บาท") ? "บ." : "%";
                        newR["DisplayText"] = $"{r["description"]} (ลด {Convert.ToDecimal(r["discount_value"]):N0} {type})";
                        dDt.Rows.Add(newR);
                    }

                    comboPromoCode.DataSource = dDt;
                    comboPromoCode.DisplayMember = "DisplayText";
                    comboPromoCode.ValueMember = "promo_id";
                }
                catch (Exception ex) { Debug.WriteLine("Promo Error: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        private void CalculateOrderSummary()
        {
            decimal shippingFee = 50.00m;
            decimal totalBeforeDiscount = _totalPrice + shippingFee;
            decimal finalNet = totalBeforeDiscount - _discountValue;
            if (finalNet < 0) finalNet = 0;

            txtSubTotal.Text = _totalPrice.ToString("N2");
            label6.Text = "ลดไป : " + _discountValue.ToString("N2") + " บาท";
            lblShippingFee.Text = "ค่าจัดส่ง : " + shippingFee.ToString("N2") + " บาท";
            lblFinalPrice.Text = finalNet.ToString("N2");
        }

        // ⭐️ แก้ไขฟังก์ชันชำระเงินให้รองรับการซื้อชิ้นเดียว ⭐️
        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (txtShippingAddress.Text.Length < 10 || txtShippingAddress.Text.Contains("กรุณาเพิ่ม"))
            {
                MessageBox.Show("กรุณาระบุที่อยู่จัดส่ง"); return;
            }

            decimal finalAmount = (_totalPrice - _discountValue) + 50.00m;

            if (db.OpenConnection())
            {
                MySqlTransaction tr = db.GetConnection().BeginTransaction();
                try
                {
                    // 1. บันทึกหัวออเดอร์
                    string sqlO = @"INSERT INTO orders (user_id, order_date, total_amount, payment_method, shipping_address, status) 
                                    VALUES (@uid, NOW(), @total, 'QR Code', @addr, 'รอตรวจสอบ'); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmd1 = new MySqlCommand(sqlO, db.GetConnection(), tr);
                    cmd1.Parameters.AddWithValue("@uid", CurrentUserID);
                    cmd1.Parameters.AddWithValue("@total", finalAmount);
                    cmd1.Parameters.AddWithValue("@addr", txtShippingAddress.Text);
                    int orderId = Convert.ToInt32(cmd1.ExecuteScalar());

                    // 2. บันทึกรายการสินค้า (แยกเงื่อนไขซื้อชิ้นเดียว/ตะกร้า)
                    if (_singleProductId > 0)
                    {
                        // กรณีซื้อชิ้นเดียว: INSERT ตรงๆ จากตาราง products
                        string sqlI = @"INSERT INTO order_details (order_id, product_id, quantity, price_at_order, cost_at_order) 
                                        SELECT @oid, product_id, 1, price, total_cost FROM products WHERE product_id = @pid";
                        MySqlCommand cmd2 = new MySqlCommand(sqlI, db.GetConnection(), tr);
                        cmd2.Parameters.AddWithValue("@oid", orderId);
                        cmd2.Parameters.AddWithValue("@pid", _singleProductId);
                        cmd2.ExecuteNonQuery();

                        // ลดสต็อกสินค้าตัวนั้น
                        new MySqlCommand($"UPDATE products SET stock_quantity = stock_quantity - 1 WHERE product_id = {_singleProductId}", db.GetConnection(), tr).ExecuteNonQuery();
                    }
                    else
                    {
                        // กรณีซื้อจากตะกร้า: โค้ดเดิม
                        string where = (_selectedCartItemIds != null) ? $"WHERE ci.cart_item_id IN ({string.Join(",", _selectedCartItemIds)})" : $"WHERE ci.user_id = {CurrentUserID}";
                        string sqlI = $@"INSERT INTO order_details (order_id, product_id, quantity, price_at_order, cost_at_order) 
                                        SELECT @oid, ci.product_id, ci.quantity, p.price, p.total_cost 
                                        FROM cart_items ci JOIN products p ON ci.product_id = p.product_id {where}";
                        MySqlCommand cmd2 = new MySqlCommand(sqlI, db.GetConnection(), tr);
                        cmd2.Parameters.AddWithValue("@oid", orderId); cmd2.ExecuteNonQuery();

                        new MySqlCommand($"UPDATE products p JOIN cart_items ci ON p.product_id = ci.product_id SET p.stock_quantity = p.stock_quantity - ci.quantity {where}", db.GetConnection(), tr).ExecuteNonQuery();
                        new MySqlCommand($"DELETE FROM cart_items {(where.Replace("ci.", ""))}", db.GetConnection(), tr).ExecuteNonQuery();
                    }

                    tr.Commit();
                    db.CloseConnection();

                    Form_ShowQRCode qrPage = new Form_ShowQRCode(orderId, finalAmount);
                    qrPage.ShowDialog();

                    Page1_form mainForm = Application.OpenForms.OfType<Page1_form>().FirstOrDefault();
                    if (mainForm != null) mainForm.ShowHome();
                    this.Close();
                }
                catch (Exception ex) { tr.Rollback(); MessageBox.Show("Error: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // --- ส่วนลด และ ที่อยู่ (เหมือนเดิม) ---
        private void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            if (comboPromoCode.SelectedValue != null && Convert.ToInt32(comboPromoCode.SelectedValue) > 0)
            {
                if (db.OpenConnection())
                {
                    try
                    {
                        string sql = "SELECT discount_value, discount_type FROM promotions WHERE promo_id = @pid";
                        MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                        cmd.Parameters.AddWithValue("@pid", comboPromoCode.SelectedValue);
                        MySqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            decimal val = Convert.ToDecimal(reader["discount_value"]);
                            string type = reader["discount_type"].ToString();
                            decimal totalBeforeDiscount = _totalPrice + 50.00m;
                            _discountValue = type.Contains("บาท") ? val : (totalBeforeDiscount * val) / 100;
                        }
                        reader.Close();
                    }
                    finally { db.CloseConnection(); }
                }
            }
            else { _discountValue = 0; }
            CalculateOrderSummary();
        }

        private void btnSelectAddress_Click(object sender, EventArgs e)
        {
            txtShippingAddress.ReadOnly = !txtShippingAddress.ReadOnly;
            if (!txtShippingAddress.ReadOnly) { txtShippingAddress.Focus(); txtShippingAddress.BackColor = Color.White; btnSelectAddress.Text = "บันทึกที่อยู่"; }
            else { SaveAddressToDatabase(); btnSelectAddress.Text = "เปลี่ยนที่อยู่จัดส่ง"; txtShippingAddress.BackColor = SystemColors.Control; }
        }

        private void SaveAddressToDatabase()
        {
            if (db.OpenConnection())
            {
                try
                {
                    string checkSql = "SELECT COUNT(*) FROM shipping_addresses WHERE customer_id = (SELECT customer_id FROM customers WHERE user_id = @u)";
                    MySqlCommand cmdCheck = new MySqlCommand(checkSql, db.GetConnection());
                    cmdCheck.Parameters.AddWithValue("@u", CurrentUserID);
                    int exists = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    string sql = exists > 0 ? "UPDATE shipping_addresses SET address_detail=@a WHERE customer_id = (SELECT customer_id FROM customers WHERE user_id = @u)"
                                            : "INSERT INTO shipping_addresses (customer_id, address_detail, is_default) VALUES ((SELECT customer_id FROM customers WHERE user_id = @u), @a, 1)";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@a", txtShippingAddress.Text.Trim()); cmd.Parameters.AddWithValue("@u", CurrentUserID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("บันทึกที่อยู่เรียบร้อยแล้ว");
                }
                finally { db.CloseConnection(); }
            }
        }
    }
}