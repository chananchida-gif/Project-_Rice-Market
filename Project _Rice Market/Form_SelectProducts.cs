using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace Project__Rice_Market
{
    public partial class Form_SelectProducts : Form
    {
        // รายการ ID สินค้าที่เลือก
        public List<int> SelectedProductIds { get; private set; } = new List<int>();

        private ricedatabase db = new ricedatabase();
        private Admin_Dashboard mainDashboard;
        private PromotionDraftData draftData;

        public Form_SelectProducts()
        {
            InitializeComponent();
            InitializeProductForm();
        }

        public Form_SelectProducts(Admin_Dashboard dashboard, List<int> initialIds, PromotionDraftData draft)
        {
            InitializeComponent();
            this.mainDashboard = dashboard;
            this.SelectedProductIds = initialIds ?? new List<int>();
            this.draftData = draft;

            InitializeProductForm();
        }

        private void InitializeProductForm()
        {
            // ตั้งค่าความสูงแถวให้เห็นรูปชัดเจน
            dgvProductList.RowTemplate.Height = 100;
            dgvSelectedProducts.RowTemplate.Height = 100;

            // 1. โหลด 14 หมวดหมู่เข้าตัวกรอง
            LoadCategoryItems();

            // 2. ตั้งค่าตัวเลือก ประเภท/การเรียงลำดับ (cmbSortFilter)
            cmbSortFilter.Items.Clear();
            cmbSortFilter.Items.AddRange(new string[] { "ล่าสุด", "ชื่อสินค้า (ก-ฮ)", "ราคาน้อยไปมาก", "ราคามากไปน้อย" });
            cmbSortFilter.SelectedIndex = 0;

            // 3. โหลดสินค้าทั้งหมดขึ้นมาครั้งแรก
            LoadProductList();
            UpdateSelectedProductsDisplay();
        }

        // =================================================================================
        // 1. ระบบจัดการหมวดหมู่ (14 รายการ)
        // =================================================================================
        private void LoadCategoryItems()
        {
            // รายการหมวดหมู่ทั้ง 14 อย่างที่คุณระบุมา
            string[] categories = {
                "ข้าวเจ้า", "ข้าวเหนียว", "ข้าวไม่ขัดสี", "ยุโรป", "เอเชียตะวันออก",
                "เอเชียใต้", "ตะวันออกเฉียงใต้", "เมล็ดข้าวเจ้า", "เมล็ดข้าวเหนียว",
                "ชุดทดลองปลูก", "ผลิตภัณฑ์สุขภาพจากข้าว", "ข้าวแปรรูป", "สินค้าเพื่อความงาม", "อาหารสัตว์และปุ๋ย"
            };

            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("--- ทั้งหมด ---");
            cmbCategoryFilter.Items.AddRange(categories);
            cmbCategoryFilter.SelectedIndex = 0;
        }

        // =================================================================================
        // 2. ระบบค้นหา (หัวใจหลัก: ค้นหาด้วยตัวอะไรก็ได้)
        // =================================================================================
        private void LoadProductList(string searchKeyword = "")
        {
            string categoryFilter = cmbCategoryFilter.SelectedItem?.ToString() ?? "--- ทั้งหมด ---";
            string sortType = cmbSortFilter.SelectedItem?.ToString() ?? "ล่าสุด";

            // เริ่มเขียน SQL Query (ใช้ LEFT JOIN กับตาราง categories ถ้ามี หรือใช้ชื่อตรงๆ)
            // ค้นหาในชื่อสินค้า (product_name) หรือ หน่วย (unit_of_measure)
            string sql = @"SELECT p.product_id, p.product_name, p.price, p.unit_of_measure, p.image_path 
                           FROM products p 
                           LEFT JOIN product_categories c ON p.category_id = c.category_id 
                           WHERE 1=1 ";

            // กรองด้วยคำค้นหา (ค้นหาด้วยตัวอะไรก็ได้)
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                sql += " AND (p.product_name LIKE @search OR p.unit_of_measure LIKE @search) ";
            }

            // กรองด้วยหมวดหมู่ (ถ้าเลือก)
            if (categoryFilter != "--- ทั้งหมด ---")
            {
                sql += " AND c.category_name = @catName ";
            }

            // การเรียงลำดับ
            switch (sortType)
            {
                case "ชื่อสินค้า (ก-ฮ)": sql += " ORDER BY p.product_name ASC"; break;
                case "ราคาน้อยไปมาก": sql += " ORDER BY p.price ASC"; break;
                case "ราคามากไปน้อย": sql += " ORDER BY p.price DESC"; break;
                default: sql += " ORDER BY p.product_id DESC"; break;
            }

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");
                    cmd.Parameters.AddWithValue("@catName", categoryFilter);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProductList.Rows.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        int pid = Convert.ToInt32(row["product_id"]);
                        string name = row["product_name"].ToString();
                        decimal price = Convert.ToDecimal(row["price"]);
                        string unit = row["unit_of_measure"].ToString();
                        string imgPath = row["image_path"].ToString();

                        string detail = $"ชื่อ: {name}\nราคา: {price:N2} บ. / {unit}";
                        Image img = LoadImageFromPath(imgPath);
                        bool isChecked = SelectedProductIds.Contains(pid);

                        // เพิ่มลงตาราง (รูป, รายละเอียด, Checkbox, ID)
                        dgvProductList.Rows.Add(img, detail, isChecked, pid);
                    }
                }
                catch (Exception ex) { MessageBox.Show("ค้นหาผิดพลาด: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // =================================================================================
        // 3. EVENT HANDLERS (ปุ่มและการเลือก)
        // =================================================================================

        // ค้นหาทันทีเมื่อพิมพ์
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProductList(txtSearch.Text);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProductList(txtSearch.Text);
        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategoryFilter.Focused) LoadProductList(txtSearch.Text);
        }

        private void cmbSortFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSortFilter.Focused) LoadProductList(txtSearch.Text);
        }

        // การคลิกเลือกสินค้าในตารางซ้าย
        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductList.Columns[e.ColumnIndex].Name == "ColSelect")
            {
                dgvProductList.EndEdit();
                bool isChecked = Convert.ToBoolean(dgvProductList.Rows[e.RowIndex].Cells["ColSelect"].Value);
                int pid = Convert.ToInt32(dgvProductList.Rows[e.RowIndex].Cells["ColProductId"].Value);

                if (isChecked) { if (!SelectedProductIds.Contains(pid)) SelectedProductIds.Add(pid); }
                else { SelectedProductIds.Remove(pid); }

                UpdateSelectedProductsDisplay();
            }
        }

        // อัปเดตตารางขวามือ (สินค้าที่เลือก)
        // --- ส่วนการแสดงผลสินค้าที่เลือก (ตารางขวา) ---
        private void UpdateSelectedProductsDisplay()
        {
            try
            {
                dgvSelectedProducts.Rows.Clear();
                if (SelectedProductIds.Count == 0) return;

                string idList = string.Join(",", SelectedProductIds);
                // ดึงข้อมูลสินค้าที่เลือกมาแสดง
                string sql = $"SELECT product_id, product_name, price, unit_of_measure, image_path FROM products WHERE product_id IN ({idList}) ORDER BY FIELD(product_id, {idList})";

                if (db.OpenConnection())
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    MySqlDataReader reader = cmd.ExecuteReader();

                    // ดึงรูปไอคอนถังขยะจาก Resources (ตรวจสอบว่ามีชื่อนี้ในโปรเจกต์คุณไหม)
                    // ถ้าไม่มี ให้ใช้รูปกากบาทแดง หรือโหลดไฟล์รูปแทน
                    // ใช้ฟังก์ชัน ByteArrayToImage ที่มีอยู่แล้วมาช่วยแปลง
                    Image removeIcon = ByteArrayToImage(Properties.Resources.RemoveIcon);

                    while (reader.Read())
                    {
                        int pid = Convert.ToInt32(reader["product_id"]);
                        string detail = $"{reader["product_name"]}\nราคา: {Convert.ToDecimal(reader["price"]):N2} / {reader["unit_of_measure"]}";
                        Image img = LoadImageFromPath(reader["image_path"].ToString());

                        // ⭐️ แถวที่เพิ่มต้องตรงกับลำดับ: [0]รูปสินค้า, [1]รายละเอียด, [2]ไอคอนลบ, [3]ID
                        dgvSelectedProducts.Rows.Add(img, detail, removeIcon, pid);
                    }
                    reader.Close();

                    // บังคับให้ช่องรูปแสดงแบบ Zoom เพื่อให้รูปไม่ยืด
                    ((DataGridViewImageColumn)dgvSelectedProducts.Columns[0]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                    ((DataGridViewImageColumn)dgvSelectedProducts.Columns[2]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
            }
            catch (Exception ex) { MessageBox.Show("Display Error: " + ex.Message); }
            finally { db.CloseConnection(); }
        }

        // --- ปุ่มลบสินค้าในตารางขวา ---
        private void dgvSelectedProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // ตรวจสอบว่าคลิกที่คอลัมน์ที่ 2 (คอลัมน์ลบ) หรือเช็คจากชื่อ ColRemoveIcon
            if (e.RowIndex >= 0 && (dgvSelectedProducts.Columns[e.ColumnIndex].Name == "ColRemoveIcon" || e.ColumnIndex == 2))
            {
                // ดึง ID จากคอลัมน์ซ่อน (Index 3)
                int pid = Convert.ToInt32(dgvSelectedProducts.Rows[e.RowIndex].Cells[3].Value);

                // ลบออกจากรายการที่เลือก
                SelectedProductIds.Remove(pid);

                // รีเฟรชตารางขวา
                UpdateSelectedProductsDisplay();

                // ⭐️ สำคัญ: ต้องไปปลดติ๊กถูกในตารางซ้ายด้วย ⭐️
                foreach (DataGridViewRow row in dgvProductList.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ColProductId"].Value) == pid)
                    {
                        row.Cells["ColSelect"].Value = false;
                        break;
                    }
                }
            }
        }

        // --- ปุ่มยกเลิกด้านล่าง ---
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // กลับไปหน้า Set Promotion โดยไม่เซฟค่าใหม่ (หรือใช้ข้อมูล Draft เดิม)
            if (this.mainDashboard != null)
            {
                Form_SetPromotion promoForm = new Form_SetPromotion(this.mainDashboard);
                // ส่งค่าเดิมกลับไป (ไม่ต้องเปลี่ยนอะไร)
                promoForm.RestoreDraftData(this.draftData, null);
                this.mainDashboard.LoadChildForm(promoForm);
            }
            else
            {
                this.Close();
            }
        }
        // ปุ่มบันทึกและกลับไปหน้าสร้างโปรโมชั่น
        private void btnSaveSelected_Click(object sender, EventArgs e)
        {
            if (this.mainDashboard != null)
            {
                Form_SetPromotion promoForm = new Form_SetPromotion(this.mainDashboard);
                promoForm.RestoreDraftData(this.draftData, this.SelectedProductIds);
                this.mainDashboard.LoadChildForm(promoForm);
            }
            else { this.Close(); }
        }

        // =================================================================================
        // 4. HELPERS (จัดการรูปภาพ)
        // =================================================================================
        private Image LoadImageFromPath(string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                try { return Image.FromFile(path); } catch { }
            }
            return ByteArrayToImage(Properties.Resources.NoImage);
        }

        private Image ByteArrayToImage(byte[] b)
        {
            if (b == null || b.Length == 0) return null;
            using (MemoryStream ms = new MemoryStream(b)) return Image.FromStream(ms);
        }


    }
}