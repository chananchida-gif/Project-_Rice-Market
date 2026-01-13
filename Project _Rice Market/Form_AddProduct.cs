using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace Project__Rice_Market
{
    public partial class Form_AddProduct : Form
    {
        private ricedatabase db = new ricedatabase();
        private string imagePath = "";

        public Form_AddProduct()
        {
            InitializeComponent();

            // ตั้งค่าเริ่มต้น
            dtpExpiryDate.Value = DateTime.Now.AddYears(1);
            txtProductID.Enabled = false;

            // ⭐️ เชื่อม Event การเปลี่ยน "หมวดหมู่" (cmbCategory) เพื่อโหลด "ประเภท" (comboBox1)
            this.cmbCategory.SelectedIndexChanged += new EventHandler(cmbCategory_SelectedIndexChanged);
        }

        private void Form_AddProduct_Load(object sender, EventArgs e)
        {
            SetupMainCategories();
        }

        // 1. ตั้งค่าหมวดหมู่หลัก 3 กลุ่ม ลงในช่อง cmbCategory
        private void SetupMainCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("ข้าวบรรจุภัณฑ์");
            cmbCategory.Items.Add("ชุดเมล็ดข้าวปลูก");
            cmbCategory.Items.Add("ผลิตภัณฑ์จากข้าว");

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0; // เลือกอันแรกให้อัตโนมัติ
        }

        // 2. เมื่อเลือก "หมวดหมู่" (cmbCategory) ให้โหลดข้อมูลลงช่อง "ประเภท" (comboBox1)
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem == null) return;

            string selectedGroup = cmbCategory.SelectedItem.ToString();
            LoadSubCategories(selectedGroup);
        }

        private void LoadSubCategories(string mainGroupName)
        {
            // ล้างข้อมูลเก่าในช่อง ประเภท
            comboBox1.DataSource = null;
            comboBox1.Items.Clear();

            // SQL: ดึงประเภทย่อยตามกลุ่มหลักที่เลือก
            string sql = "SELECT category_id, category_name FROM product_categories WHERE main_group = @group ORDER BY category_name";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@group", mainGroupName);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        comboBox1.DataSource = dt;
                        comboBox1.DisplayMember = "category_name"; // แสดงชื่อประเภท (ข้าวเจ้า, ข้าวเหนียว ฯลฯ)
                        comboBox1.ValueMember = "category_id";     // เก็บ ID ไว้เบื้องหลัง
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error โหลดประเภท: {ex.Message}");
                }
                finally { db.CloseConnection(); }
            }
        }

        // 3. ปุ่มเลือกรูปภาพ
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFile.FileName;
                imagePath = imagePath.Replace("\"", ""); // ล้างเครื่องหมาย "

                using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    pbImage.Image = Image.FromStream(stream);
                }
                pbImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // 4. ปุ่มบันทึกสินค้า
        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            // ตรวจสอบความถูกต้องเบื้องต้น
            if (string.IsNullOrWhiteSpace(txtName.Text) || comboBox1.SelectedValue == null || string.IsNullOrWhiteSpace(imagePath))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า, เลือกประเภทสินค้า, และเลือกรูปภาพ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtStock.Text, out int stock) ||
                !decimal.TryParse(txtTotalCost.Text, out decimal cost))
            {
                MessageBox.Show("กรุณากรอกตัวเลข ราคา/สต็อก/ต้นทุน ให้ถูกต้อง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ดึง category_id จากช่อง comboBox1 (ประเภท)
            int categoryId = Convert.ToInt32(comboBox1.SelectedValue);

            string sql = @"INSERT INTO products (product_name, brand, description, price, total_cost, category_id, 
                           stock_quantity, initial_stock, expiry_date, image_path, unit_of_measure, weight_quantity) 
                           VALUES (@name, @brand, @desc, @price, @cost, @catId, @stock, @initialStock, @expiryDate, @imgPath, @unit, @weight)";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@desc", txtDetail.Text);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@catId", categoryId);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@initialStock", string.IsNullOrWhiteSpace(txtInitialStock.Text) ? 0 : int.Parse(txtInitialStock.Text));
                    cmd.Parameters.AddWithValue("@expiryDate", dtpExpiryDate.Value);
                    cmd.Parameters.AddWithValue("@imgPath", imagePath);
                    cmd.Parameters.AddWithValue("@unit", cmbUnit.Text);
                    cmd.Parameters.AddWithValue("@weight", txtQuantity.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("บันทึกสินค้าใหม่สำเร็จแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error บันทึกข้อมูล: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { db.CloseConnection(); }
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtBrand.Clear();
            txtDetail.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtTotalCost.Clear();
            txtInitialStock.Clear();
            txtQuantity.Clear();
            pbImage.Image = null;
            imagePath = "";

            // รีเซ็ตช่องเลือก
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            cmbUnit.SelectedIndex = -1;
            dtpExpiryDate.Value = DateTime.Now.AddYears(1);

            txtName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}