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
            
            dgvProductList.RowTemplate.Height = 100;
            dgvSelectedProducts.RowTemplate.Height = 100;

            
            LoadCategoryItems();

            
            cmbSortFilter.Items.Clear();
            cmbSortFilter.Items.AddRange(new string[] { "ล่าสุด", "ชื่อสินค้า (ก-ฮ)", "ราคาน้อยไปมาก", "ราคามากไปน้อย" });
            cmbSortFilter.SelectedIndex = 0;

           
            LoadProductList();
            UpdateSelectedProductsDisplay();
        }

        
        private void LoadCategoryItems()
        {
            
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

        
        private void LoadProductList(string searchKeyword = "")
        {
            string categoryFilter = cmbCategoryFilter.SelectedItem?.ToString() ?? "--- ทั้งหมด ---";
            string sortType = cmbSortFilter.SelectedItem?.ToString() ?? "ล่าสุด";

            
            string sql = @"SELECT p.product_id, p.product_name, p.price, p.unit_of_measure, p.image_path 
                           FROM products p 
                           LEFT JOIN product_categories c ON p.category_id = c.category_id 
                           WHERE 1=1 ";

            
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                sql += " AND (p.product_name LIKE @search OR p.unit_of_measure LIKE @search) ";
            }

           
            if (categoryFilter != "--- ทั้งหมด ---")
            {
                sql += " AND c.category_name = @catName ";
            }

            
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

                        
                        dgvProductList.Rows.Add(img, detail, isChecked, pid);
                    }
                }
                catch (Exception ex) { MessageBox.Show("ค้นหาผิดพลาด: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }
        
        //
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

        
        private void UpdateSelectedProductsDisplay()
        {
            try
            {
                dgvSelectedProducts.Rows.Clear();
                if (SelectedProductIds.Count == 0) return;

                string idList = string.Join(",", SelectedProductIds);
                
                string sql = $"SELECT product_id, product_name, price, unit_of_measure, image_path FROM products WHERE product_id IN ({idList}) ORDER BY FIELD(product_id, {idList})";

                if (db.OpenConnection())
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    MySqlDataReader reader = cmd.ExecuteReader();

                    
                    Image removeIcon = ByteArrayToImage(Properties.Resources.RemoveIcon);

                    while (reader.Read())
                    {
                        int pid = Convert.ToInt32(reader["product_id"]);
                        string detail = $"{reader["product_name"]}\nราคา: {Convert.ToDecimal(reader["price"]):N2} / {reader["unit_of_measure"]}";
                        Image img = LoadImageFromPath(reader["image_path"].ToString());

                       
                        dgvSelectedProducts.Rows.Add(img, detail, removeIcon, pid);
                    }
                    reader.Close();

                    
                    ((DataGridViewImageColumn)dgvSelectedProducts.Columns[0]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                    ((DataGridViewImageColumn)dgvSelectedProducts.Columns[2]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
            }
            catch (Exception ex) { MessageBox.Show("Display Error: " + ex.Message); }
            finally { db.CloseConnection(); }
        }

        
        private void dgvSelectedProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex >= 0 && (dgvSelectedProducts.Columns[e.ColumnIndex].Name == "ColRemoveIcon" || e.ColumnIndex == 2))
            {
                
                int pid = Convert.ToInt32(dgvSelectedProducts.Rows[e.RowIndex].Cells[3].Value);

                
                SelectedProductIds.Remove(pid);

                
                UpdateSelectedProductsDisplay();

                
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

        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            
            if (this.mainDashboard != null)
            {
                Form_SetPromotion promoForm = new Form_SetPromotion(this.mainDashboard);
                
                promoForm.RestoreDraftData(this.draftData, null);
                this.mainDashboard.LoadChildForm(promoForm);
            }
            else
            {
                this.Close();
            }
        }
       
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