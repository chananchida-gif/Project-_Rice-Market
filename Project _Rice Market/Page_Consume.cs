using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Page_Consume : Form
    {
        private ricedatabase db = new ricedatabase();

        public Page_Consume()
        {
            InitializeComponent();
            this.Load += (s, e) => {
                SetupComboBox(LocalRice);
                SetupComboBox(ImportRice);
                FilterAndDisplayProducts();
            };
        }

        private void SetupComboBox(ComboBox cb)
        {
            if (cb != null && !cb.Items.Contains("ทั้งหมด"))
            {
                cb.Items.Insert(0, "ทั้งหมด");
                cb.SelectedIndex = 0;
            }
        }

        private void FilterAndDisplayProducts()
        {
            string subType = (LocalRice.Text != "ทั้งหมด") ? LocalRice.Text : (ImportRice.Text != "ทั้งหมด" ? ImportRice.Text : null);
            DataTable dt = db.GetProductsByMainGroup("ข้าวบรรจุภัณฑ์", subType);
            DisplayProducts(dt, ConsumeProducts);
        }

        private void LocalRice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LocalRice.Focused && LocalRice.SelectedIndex > 0) ImportRice.SelectedIndex = 0;
            FilterAndDisplayProducts();
        }

        private void ImportRice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ImportRice.Focused && ImportRice.SelectedIndex > 0) LocalRice.SelectedIndex = 0;
            FilterAndDisplayProducts();
        }

        // ⭐️ ฟังก์ชันวาดรายการสินค้า
        private void DisplayProducts(DataTable dt, Panel targetPanel)
        {
            targetPanel.Controls.Clear();
            if (dt == null || dt.Rows.Count == 0) return;

            foreach (DataRow row in dt.Rows)
            {
                ProductItemControl item = new ProductItemControl();
                item.LoadProductData(row);
                item.Size = new Size(200, 280);
                item.Margin = new Padding(10);

                // คลิกดูรายละเอียด
                item.ProductClicked += (s, pid) => {
                    if (this.TopLevelControl is Page1_form main) main.SwitchToForm(new Page_ProductDetail(pid));
                };

                // คลิกซื้อทันที (ชิ้นเดียว)
                item.BuyNowClicked += (s, pid) => {
                    if (this.TopLevelControl is Page1_form main) main.SwitchToForm(new Page_Checkout(pid));
                };

                targetPanel.Controls.Add(item);
            }
        }

        // ⭐️ ฟังก์ชันรับคำสั่งค้นหาจากหน้าหลัก
        public void SearchData(string keyword)
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = @"SELECT p.* FROM products p 
                                   JOIN product_categories c ON p.category_id = c.category_id 
                                   WHERE c.main_group = 'ข้าวบรรจุภัณฑ์' 
                                   AND (p.product_name LIKE @key OR p.description LIKE @key)";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);
                    DisplayProducts(dt, ConsumeProducts);
                }
                finally { db.CloseConnection(); }
            }
        }
    }
}