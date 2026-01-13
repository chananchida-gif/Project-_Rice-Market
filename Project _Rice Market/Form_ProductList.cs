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
    public partial class Form_ProductList : Form
    {
        private ricedatabase db = new ricedatabase();
        private int selectedProductId = 0;
        private string currentImagePath = "";
        private string originalImagePath = "";
        private bool isNewImageSelected = false;

        public Form_ProductList(string employeeName)
        {
            InitializeComponent();

            dtpDateAddedEdit.Enabled = false;
            dtpLastUpdatedEdit.Enabled = false;

            SetupFilters();
            SetupEditPanel();
            LoadAndDisplayProducts();
            SetupInitialUI();
        }

        private void SetupFilters()
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.AddRange(new string[] { "ทุกหมวดหมู่", "ข้าวบรรจุภัณฑ์", "ชุดเมล็ดข้าวปลูก", "ผลิตภัณฑ์ที่ทำจากข้าว" });
            cmbCategoryFilter.SelectedIndex = 0;

            cmbCategoryFilter.SelectedIndexChanged += (s, e) => LoadAndDisplayProducts();
            txtSearchQuery.TextChanged += (s, e) => LoadAndDisplayProducts();
        }

        private void LoadAndDisplayProducts()
        {
            string searchTerm = txtSearchQuery.Text.Trim();
            string mainGroupFilter = cmbCategoryFilter.SelectedItem?.ToString();

            string sql = @"SELECT p.product_id, p.product_name, c.category_name, c.main_group, p.brand, p.price, p.stock_quantity 
                           FROM products p 
                           JOIN product_categories c ON p.category_id = c.category_id 
                           WHERE 1=1 ";

            if (!string.IsNullOrEmpty(searchTerm))
                sql += " AND (p.product_name LIKE @search OR p.brand LIKE @search) ";

            if (mainGroupFilter != "ทุกหมวดหมู่" && !string.IsNullOrEmpty(mainGroupFilter))
                sql += " AND c.main_group = @main ";

            sql += " ORDER BY p.product_id DESC";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    cmd.Parameters.AddWithValue("@main", mainGroupFilter);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProductList.DataSource = dt;
                    StyleDataGridView();
                }
                finally { db.CloseConnection(); }
            }
        }

        private void SetupEditPanel()
        {
            cmbCategoryEdit.Items.Clear();
            cmbCategoryEdit.Items.AddRange(new string[] { "ข้าวบรรจุภัณฑ์", "ชุดเมล็ดข้าวปลูก", "ผลิตภัณฑ์ที่ทำจากข้าว" });

            cmbCategoryEdit.SelectedIndexChanged += (s, e) => {
                if (cmbCategoryEdit.SelectedItem != null)
                {
                    LoadSubCategoriesToEdit(cmbCategoryEdit.SelectedItem.ToString());
                }
            };
        }

        // ⭐️ แก้ไข Error: GetConnectionString
        private void LoadSubCategoriesToEdit(string mainGroup)
        {
            comboBox1.Enabled = true;
            comboBox1.DataSource = null;
            comboBox1.Items.Clear();

            if (db.OpenConnection())
            {
                try
                {
                    string sql = "SELECT category_id, category_name FROM product_categories WHERE main_group = @group ORDER BY category_name";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@group", mainGroup.Trim());
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        comboBox1.DataSource = dt;
                        comboBox1.DisplayMember = "category_name";
                        comboBox1.ValueMember = "category_id";
                    }
                }
                finally { db.CloseConnection(); }
            }
        }

        private void dgvProductList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductId = Convert.ToInt32(dgvProductList.Rows[e.RowIndex].Cells["product_id"].Value);
                DisplayProductDetails(selectedProductId);
            }
        }

        // ⭐️ แก้ไข Error: ExecuteScalar และการดึงข้อมูลที่หายไป
        private void DisplayProductDetails(int productId)
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = @"SELECT p.*, c.main_group, c.category_name 
                                   FROM products p 
                                   JOIN product_categories c ON p.category_id = c.category_id 
                                   WHERE p.product_id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@id", productId);

                    string mainGroup = "";
                    int categoryId = 0;
                    string imgPath = "";

                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtProductIdDisplay.Text = r["product_id"].ToString();
                            txtNameEdit.Text = r["product_name"]?.ToString();
                            txtBrandEdit.Text = r["brand"]?.ToString() ?? "";
                            txtDescriptionEdit.Text = r["description"]?.ToString() ?? "";
                            txtPriceEdit.Text = Convert.ToDecimal(r["price"]).ToString("N2");
                            txtTotalCostEdit.Text = Convert.ToDecimal(r["total_cost"]).ToString("N2");
                            txtStockEdit.Text = r["stock_quantity"].ToString();
                            txtQuantityEdit.Text = r["weight_quantity"]?.ToString() ?? "";
                            txtCostPerUnitEdit.Text = r["cost_per_unit"]?.ToString() ?? "";
                            txtInitialStockEdit.Text = r["initial_stock"]?.ToString() ?? "";

                            if (r["expiry_date"] != DBNull.Value) dtpExpiryEdit.Value = Convert.ToDateTime(r["expiry_date"]);
                            if (r["date_added"] != DBNull.Value) dtpDateAddedEdit.Value = Convert.ToDateTime(r["date_added"]);
                            if (r["last_updated"] != DBNull.Value) dtpLastUpdatedEdit.Value = Convert.ToDateTime(r["last_updated"]);

                            cmbUnitMeasureEdit.Text = r["unit_of_measure"]?.ToString() ?? "";
                            mainGroup = r["main_group"].ToString();
                            categoryId = Convert.ToInt32(r["category_id"]);
                            imgPath = r["image_path"]?.ToString() ?? "";
                        }
                    }

                    // ปิดการเชื่อมต่อชั่วคราวเพื่อโหลด ComboBox ย่อย
                    db.CloseConnection();

                    cmbCategoryEdit.Text = mainGroup;
                    LoadSubCategoriesToEdit(mainGroup);
                    comboBox1.SelectedValue = categoryId;

                    originalImagePath = imgPath;
                    currentImagePath = originalImagePath;
                    isNewImageSelected = false;
                    LoadImageToPreview(originalImagePath);
                }
                catch (Exception ex) { MessageBox.Show("Detail Error: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        private void btnUpdateProduct_Click_1(object sender, EventArgs e)
        {
            if (selectedProductId <= 0 || comboBox1.SelectedValue == null) return;
            int categoryId = Convert.ToInt32(comboBox1.SelectedValue);
            string finalImagePath = originalImagePath;

            if (isNewImageSelected && !string.IsNullOrEmpty(currentImagePath))
            {
                try
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(currentImagePath);
                    finalImagePath = Path.Combine("product_images", fileName);
                    File.Copy(currentImagePath, Path.Combine(Application.StartupPath, finalImagePath), true);
                }
                catch { return; }
            }

            string sql = @"UPDATE products SET 
                            product_name=@name, category_id=@catId, brand=@brand, description=@desc,
                            price=@price, total_cost=@cost, stock_quantity=@stock, 
                            unit_of_measure=@unit, weight_quantity=@weight,
                            cost_per_unit=@costPerUnit, initial_stock=@initStock,
                            image_path=@imgPath, last_updated=NOW()
                           WHERE product_id = @id";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@name", txtNameEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@catId", categoryId);
                    cmd.Parameters.AddWithValue("@brand", txtBrandEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtDescriptionEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPriceEdit.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@cost", Convert.ToDecimal(txtTotalCostEdit.Text.Replace(",", "")));
                    cmd.Parameters.AddWithValue("@stock", Convert.ToInt32(txtStockEdit.Text));
                    cmd.Parameters.AddWithValue("@unit", cmbUnitMeasureEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@weight", txtQuantityEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@costPerUnit", txtCostPerUnitEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@initStock", txtInitialStockEdit.Text.Trim());
                    cmd.Parameters.AddWithValue("@imgPath", finalImagePath);
                    cmd.Parameters.AddWithValue("@id", selectedProductId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("แก้ไขข้อมูลสำเร็จ!");
                    LoadAndDisplayProducts();
                }
                finally { db.CloseConnection(); }
            }
        }

        // =================================================================================
        // 3. ฟังก์ชันเสริมและการล้างค่า
        // =================================================================================

        private void SetupInitialUI() { ClearEditFields(); }

        private void ClearEditFields()
        {
            selectedProductId = 0;
            txtNameEdit.Clear(); txtBrandEdit.Clear(); txtDescriptionEdit.Clear();
            txtPriceEdit.Clear(); txtTotalCostEdit.Clear(); txtStockEdit.Clear();
            txtQuantityEdit.Clear(); txtCostPerUnitEdit.Clear(); txtInitialStockEdit.Clear();
            txtProductIdDisplay.Text = "";
            cmbCategoryEdit.SelectedIndex = -1;
            comboBox1.DataSource = null;
            comboBox1.Enabled = false;

            // ⭐️ แก้ไข Error .Clear() ของ ComboBox
            cmbUnitMeasureEdit.SelectedIndex = -1;
            cmbUnitMeasureEdit.Text = "";

            pbImageEdit.Image = null;
            isNewImageSelected = false;
        }

        private void LoadImageToPreview(string path)
        {
            pbImageEdit.Image = null;
            if (string.IsNullOrEmpty(path)) return;
            string cleanPath = path.Replace("\"", "").Trim();
            string fullPath = Path.IsPathRooted(cleanPath) ? cleanPath : Path.Combine(Application.StartupPath, cleanPath);
            if (File.Exists(fullPath))
            {
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    pbImageEdit.Image = Image.FromStream(fs);
                pbImageEdit.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnChangeImage_Click_1(object sender, EventArgs e)
        {
            if (selectedProductId <= 0) return;
            OpenFileDialog op = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png" };
            if (op.ShowDialog() == DialogResult.OK)
            {
                currentImagePath = op.FileName;
                isNewImageSelected = true;
                pbImageEdit.Image = Image.FromFile(currentImagePath);
            }
        }

        private void StyleDataGridView()
        {
            dgvProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvProductList.Columns.Contains("product_id")) dgvProductList.Columns["product_id"].HeaderText = "ID";
            if (dgvProductList.Columns.Contains("product_name")) dgvProductList.Columns["product_name"].HeaderText = "ชื่อสินค้า";
            if (dgvProductList.Columns.Contains("category_name")) dgvProductList.Columns["category_name"].HeaderText = "ประเภท";
        }

        private void btnClearForm_Click_1(object sender, EventArgs e) { ClearEditFields(); }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบว่ามีการเลือกสินค้าหรือยัง
            if (selectedProductId <= 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าจากตารางที่ต้องการลบก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. แสดงกล่องยืนยันการลบ เพื่อป้องกันการกดพลาด
            DialogResult result = MessageBox.Show($"คุณแน่ใจหรือไม่ว่าต้องการลบสินค้า [ID: {selectedProductId}] {txtNameEdit.Text} ?\nการลบนี้จะไม่สามารถกู้คืนข้อมูลได้",
                                                  "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (db.OpenConnection())
                {
                    // ใช้ Transaction เพื่อความปลอดภัย (ลบหลายตารางต้องสำเร็จทั้งหมด)
                    MySqlTransaction tr = db.GetConnection().BeginTransaction();
                    try
                    {
                        // ขั้นตอนที่ A: ลบความสัมพันธ์ในตารางอื่นก่อน (เช่น promotion_products) 
                        // เพื่อป้องกัน Error: Foreign Key Constraint
                        string sqlDeletePromoProd = "DELETE FROM promotion_products WHERE product_id = @id";
                        MySqlCommand cmd1 = new MySqlCommand(sqlDeletePromoProd, db.GetConnection(), tr);
                        cmd1.Parameters.AddWithValue("@id", selectedProductId);
                        cmd1.ExecuteNonQuery();

                        // ขั้นตอนที่ B: ลบตัวสินค้าออกจากตาราง products
                        string sqlDeleteProduct = "DELETE FROM products WHERE product_id = @id";
                        MySqlCommand cmd2 = new MySqlCommand(sqlDeleteProduct, db.GetConnection(), tr);
                        cmd2.Parameters.AddWithValue("@id", selectedProductId);
                        cmd2.ExecuteNonQuery();

                        // บันทึกการเปลี่ยนแปลงทั้งหมด
                        tr.Commit();

                        MessageBox.Show("ลบสินค้าออกจากระบบเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 3. รีเฟรชตาราง DataGridView และ ล้างค่าในช่องกรอกข้อมูล
                        LoadAndDisplayProducts();
                        ClearEditFields();
                    }
                    catch (Exception ex)
                    {
                        // หากเกิดข้อผิดพลาดให้ย้อนกลับทั้งหมด
                        tr.Rollback();

                        // แจ้งเตือนกรณีลบไม่ได้ (ส่วนใหญ่เพราะติดประวัติการสั่งซื้อ)
                        MessageBox.Show("ไม่สามารถลบสินค้านี้ได้ เนื่องจากมีประวัติการสั่งซื้อสินค้าชิ้นนี้อยู่ในระบบ\nคำแนะนำ: ควรใช้วิธี 'ปิดการจำหน่าย' แทนการลบเด็ดขาด\nError: " + ex.Message,
                                        "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        db.CloseConnection();
                    }
                }
            }
        }
    }
}