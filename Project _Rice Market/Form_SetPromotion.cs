using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_SetPromotion : Form
    {
        private ricedatabase db = new ricedatabase();
        private Admin_Dashboard mainDashboard;
        private int selectedPromotionId = 0; // 0 = สร้างใหม่, > 0 = แก้ไข
        private string imagePathToSave = ""; // เก็บชื่อไฟล์รูป

        public Form_SetPromotion(Admin_Dashboard dashboard)
        {
            InitializeComponent();
            this.mainDashboard = dashboard;
            InitializeFormSetup();
        }

        private void InitializeFormSetup()
        {
            // ตั้งค่าพื้นฐาน
            comboBox3.SelectedIndex = 0;
            cmbCurrency.SelectedIndex = 0;
            dgvPromotionList.AutoGenerateColumns = true;
            dgvPromotionList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            SetupParticipatingProductsTable(); // ⭐️ ตั้งค่าหัวตารางสินค้าก่อน
            LoadPromotionData();
            ResetForm();
        }

        // ⭐️ สร้างฟังก์ชันตั้งค่าหัวตารางให้ dgvParticipatingProducts
        private void SetupParticipatingProductsTable()
        {
            dgvParticipatingProducts.Columns.Clear();
            dgvParticipatingProducts.Columns.Add("col_pid", "รหัสสินค้า");
            dgvParticipatingProducts.Columns.Add("col_pname", "ชื่อสินค้า");
            dgvParticipatingProducts.Columns.Add("col_price", "ราคา");

            dgvParticipatingProducts.Columns["col_pid"].Visible = false; // ซ่อน ID
            dgvParticipatingProducts.Columns["col_pname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvParticipatingProducts.AllowUserToAddRows = false;
        }

        // ================== [1. ปุ่มเลือกรูปภาพโปรไฟล์] ==================
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog op = new OpenFileDialog())
            {
                op.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (op.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string folder = Path.Combine(Application.StartupPath, "PromotionImages");
                        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(op.FileName);
                        string destPath = Path.Combine(folder, fileName);
                        File.Copy(op.FileName, destPath, true);

                        imagePathToSave = fileName;
                        LoadImageToPictureBox(imagePathToSave);
                    }
                    catch (Exception ex) { MessageBox.Show("Error Image: " + ex.Message); }
                }
            }
        }

        // ================== [2. ปุ่มสร้างโปรโมชั่น (บันทึก)] ==================
        private void btnSavePromotion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPromotionID.Text)) { MessageBox.Show("กรุณาระบุรหัสโปรโมชั่น"); return; }

            if (db.OpenConnection())
            {
                MySqlTransaction tr = db.GetConnection().BeginTransaction();
                try
                {
                    // --- แก้ไข SQL ตรงนี้ (เพิ่ม image_ad_path) ---
                    string sql = selectedPromotionId == 0 ?
                        @"INSERT INTO promotions (promo_code, description, discount_type, discount_value, min_order_amount, qty_limit, start_date, end_date, is_active, image_ad_path) 
                  VALUES (@code, @desc, @type, @val, @min, @limit, @start, @end, 1, @img); SELECT LAST_INSERT_ID();" :
                        @"UPDATE promotions SET promo_code=@code, description=@desc, discount_type=@type, discount_value=@val, min_order_amount=@min, 
                  qty_limit=@limit, start_date=@start, end_date=@end, image_ad_path=@img WHERE promo_id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection(), tr);
                    cmd.Parameters.AddWithValue("@code", txtPromotionID.Text);
                    cmd.Parameters.AddWithValue("@desc", txtPromoName.Text);
                    cmd.Parameters.AddWithValue("@type", comboBox3.Text);
                    cmd.Parameters.AddWithValue("@val", decimal.TryParse(txtQtyLimit.Text, out decimal v) ? v : 0);
                    cmd.Parameters.AddWithValue("@min", decimal.TryParse(txtMaxDiscount.Text, out decimal m) ? m : 0);
                    cmd.Parameters.AddWithValue("@limit", cmbCurrency.Text);
                    cmd.Parameters.AddWithValue("@start", dtpStartDate.Value);
                    cmd.Parameters.AddWithValue("@end", dtpEndDate.Value);

                    // --- เพิ่มบรรทัดนี้เพื่อส่งชื่อไฟล์รูปเข้าไป ---
                    cmd.Parameters.AddWithValue("@img", imagePathToSave);

                    if (selectedPromotionId != 0) cmd.Parameters.AddWithValue("@id", selectedPromotionId);

                    if (selectedPromotionId == 0) selectedPromotionId = Convert.ToInt32(cmd.ExecuteScalar());
                    else cmd.ExecuteNonQuery();

                    SavePromotionProducts(selectedPromotionId, tr);

                    tr.Commit();
                    MessageBox.Show("บันทึกข้อมูลสำเร็จ!");
                    LoadPromotionData();
                    ResetForm();
                }
                catch (Exception ex) { tr.Rollback(); MessageBox.Show("Error: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // ================== [3. ฟังก์ชันรับข้อมูลกลับจากหน้าเลือกสินค้า] ==================
        public void RestoreDraftData(PromotionDraftData draft, List<int> productIds)
        {
            if (draft != null)
            {
                selectedPromotionId = draft.PromoId;
                txtPromotionID.Text = draft.PromoCode;
                txtPromoName.Text = draft.PromoName;
                txtQtyLimit.Text = draft.DiscountValue;
                txtMaxDiscount.Text = draft.ValueLimit;
                dtpStartDate.Value = draft.StartDate;
                dtpEndDate.Value = draft.EndDate;
                imagePathToSave = draft.ImagePath;
                LoadImageToPictureBox(imagePathToSave);
            }
            // ⭐️ เรียกฟังก์ชันโหลดสินค้าลงตาราง (เปลี่ยนชื่อให้ตรงกับที่คุณใช้)
            if (productIds != null) LoadParticipatingProductsByList(productIds);
        }

        // ================== [4. ฟังก์ชันเสริมอื่นๆ] ==================

        private void LoadPromotionData()
        {
            if (db.OpenConnection())
            {
                string sql = "SELECT * FROM promotions ORDER BY promo_id DESC";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, db.GetConnection());
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPromotionList.DataSource = dt;
                db.CloseConnection();
            }
        }

        private void dgvPromotionList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedPromotionId = Convert.ToInt32(dgvPromotionList.Rows[e.RowIndex].Cells["promo_id"].Value);
                DisplayPromotionDetails(selectedPromotionId); // โชว์ข้อมูลในช่องกรอก
            }
        }

        private void DisplayPromotionDetails(int id)
        {
            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand("SELECT * FROM promotions WHERE promo_id=@id", db.GetConnection());
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtPromotionID.Text = r["promo_code"].ToString();
                            txtPromoName.Text = r["description"].ToString();
                            comboBox3.Text = r["discount_type"].ToString();
                            txtQtyLimit.Text = r["discount_value"].ToString();
                            txtMaxDiscount.Text = r["min_order_amount"].ToString();
                            cmbCurrency.Text = r["qty_limit"].ToString();
                            dtpStartDate.Value = Convert.ToDateTime(r["start_date"]);
                            dtpEndDate.Value = Convert.ToDateTime(r["end_date"]);

                            // --- เพิ่มส่วนนี้: ดึงชื่อไฟล์รูปและแสดงรูป ---
                            imagePathToSave = r["image_ad_path"].ToString();
                            LoadImageToPictureBox(imagePathToSave);
                        }
                    }
                }
                finally { db.CloseConnection(); }

                LoadAssociatedProducts(id); // เรียกให้โหลดสินค้ามาแสดงต่อ
            }
        }
        private void LoadAssociatedProducts(int promoId)
        {
            // เพิ่มการเช็คและเปิด Connection ตรงนี้
            if (db.OpenConnection())
            {
                try
                {
                    dgvParticipatingProducts.Rows.Clear();
                    string sql = "SELECT p.product_id, p.product_name, p.price FROM products p " +
                                 "JOIN promotion_products pp ON p.product_id = pp.product_id WHERE pp.promo_id = @pid";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@pid", promoId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvParticipatingProducts.Rows.Add(reader[0], reader[1], Convert.ToDecimal(reader[2]).ToString("N2"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Load Associated Products: " + ex.Message);
                }
                finally
                {
                    db.CloseConnection(); // ปิด Connection เมื่อเสร็จสิ้น
                }
            }
        }

        private void btnSelectProducts_Click(object sender, EventArgs e)
        {
            PromotionDraftData draft = new PromotionDraftData
            {
                PromoId = selectedPromotionId,
                PromoCode = txtPromotionID.Text,
                PromoName = txtPromoName.Text,
                DiscountValue = txtQtyLimit.Text,
                ValueLimit = txtMaxDiscount.Text,
                StartDate = dtpStartDate.Value,
                EndDate = dtpEndDate.Value,
                ImagePath = imagePathToSave
            };

            List<int> currentIds = new List<int>();
            foreach (DataGridViewRow row in dgvParticipatingProducts.Rows)
                if (row.Cells[0].Value != null) currentIds.Add(Convert.ToInt32(row.Cells[0].Value));

            this.mainDashboard.LoadChildForm(new Form_SelectProducts(this.mainDashboard, currentIds, draft));
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (selectedPromotionId > 0)
            {
                DialogResult result = MessageBox.Show($"คุณต้องการลบโปรโมชั่น [{txtPromotionID.Text}] ใช่หรือไม่?",
                    "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DeletePromotion(selectedPromotionId);
                }
            }
            else
            {
                ResetForm(); // ถ้าไม่ได้เลือกอะไร แค่ล้างหน้าจอ
            }
        }

        private void DeletePromotion(int promoId)
        {
            if (db.OpenConnection())
            {
                MySqlTransaction tr = db.GetConnection().BeginTransaction();
                try
                {
                    // 1. ลบความสัมพันธ์สินค้าก่อน
                    string sqlDelProducts = "DELETE FROM promotion_products WHERE promo_id = @pid";
                    MySqlCommand cmd1 = new MySqlCommand(sqlDelProducts, db.GetConnection(), tr);
                    cmd1.Parameters.AddWithValue("@pid", promoId);
                    cmd1.ExecuteNonQuery();

                    // 2. ลบตัวโปรโมชั่น
                    string sqlDelPromo = "DELETE FROM promotions WHERE promo_id = @pid";
                    MySqlCommand cmd2 = new MySqlCommand(sqlDelPromo, db.GetConnection(), tr);
                    cmd2.Parameters.AddWithValue("@pid", promoId);
                    cmd2.ExecuteNonQuery();

                    tr.Commit();
                    MessageBox.Show("ลบโปรโมชั่นเรียบร้อยแล้ว");

                    db.CloseConnection(); // ปิดก่อนเรียกโหลดใหม่
                    LoadPromotionData();  // อัปเดตตารางด้านบนให้หายไป
                    ResetForm();         // ล้างช่องกรอกด้านซ้าย
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show("ไม่สามารถลบได้: " + ex.Message);
                    db.CloseConnection();
                }
            }
        }

        private void ResetForm()
        {
            selectedPromotionId = 0; imagePathToSave = "";
            txtPromotionID.Clear(); txtPromoName.Clear(); txtQtyLimit.Clear(); txtMaxDiscount.Clear();
            picPromoImage.Image = null; dgvParticipatingProducts.Rows.Clear();
        }

        private void LoadImageToPictureBox(string f)
        {
            if (string.IsNullOrEmpty(f)) return;
            string path = Path.Combine(Application.StartupPath, "PromotionImages", f);
            if (File.Exists(path)) picPromoImage.Image = Image.FromFile(path);
        }

        private void SavePromotionProducts(int promoId, MySqlTransaction tr)
        {
            new MySqlCommand($"DELETE FROM promotion_products WHERE promo_id={promoId}", db.GetConnection(), tr).ExecuteNonQuery();
            foreach (DataGridViewRow row in dgvParticipatingProducts.Rows)
            {
                if (row.Cells["col_pid"].Value != null)
                {
                    MySqlCommand ins = new MySqlCommand("INSERT INTO promotion_products (promo_id, product_id) VALUES (@pid, @pitem)", db.GetConnection(), tr);
                    ins.Parameters.AddWithValue("@pid", promoId);
                    ins.Parameters.AddWithValue("@pitem", row.Cells["col_pid"].Value);
                    ins.ExecuteNonQuery();
                }
            }
        }

        // ⭐️ เขียนโค้ดในฟังก์ชันที่เคยเป็นที่ว่าง
        private void LoadParticipatingProductsByList(List<int> ids)
        {
            dgvParticipatingProducts.Rows.Clear();
            if (ids == null || ids.Count == 0) return;

            if (db.OpenConnection())
            {
                try
                {
                    string idStr = string.Join(",", ids);
                    string sql = $"SELECT product_id, product_name, price FROM products WHERE product_id IN ({idStr})";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvParticipatingProducts.Rows.Add(reader[0], reader[1], Convert.ToDecimal(reader[2]).ToString("N2"));
                        }
                    }
                }
                finally { db.CloseConnection(); }
            }
        }
    }
}