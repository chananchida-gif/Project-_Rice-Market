using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Page_Plant : Form
    {
        private ricedatabase db = new ricedatabase();

        public Page_Plant()
        {
            InitializeComponent();
            this.Load += Page_Plant_Load;
        }

        private void Page_Plant_Load(object sender, EventArgs e)
        {
            if (Controls.Find("PlantFilter", true).FirstOrDefault() is ComboBox cmb)
            {
                cmb.Items.Clear();
                cmb.Items.AddRange(new string[] { "ทั้งหมด", "เมล็ดข้าวเจ้า", "เมล็ดข้าวเหนียว", "ชุดทดลองปลูก" });
                cmb.SelectedIndex = 0;
                cmb.SelectedIndexChanged += (s, ev) => SearchData(""); // โหลดใหม่เมื่อเปลี่ยนฟิลเตอร์
            }
            SearchData(""); // โหลดครั้งแรก
        }

        private void DisplayProducts(DataTable dt, Panel targetPanel)
        {
            targetPanel.Controls.Clear();
            if (dt == null) return;
            foreach (DataRow row in dt.Rows)
            {
                ProductItemControl item = new ProductItemControl();
                item.LoadProductData(row);
                item.Size = new Size(200, 280);
                item.Margin = new Padding(10);
                item.ProductClicked += (s, pid) => { if (this.TopLevelControl is Page1_form m) m.SwitchToForm(new Page_ProductDetail(pid)); };
                item.BuyNowClicked += (s, pid) => { if (this.TopLevelControl is Page1_form m) m.SwitchToForm(new Page_Checkout(pid)); };
                targetPanel.Controls.Add(item);
            }
        }

        public void SearchData(string keyword)
        {
            string subFilter = (Controls.Find("PlantFilter", true).FirstOrDefault() as ComboBox)?.Text;
            if (db.OpenConnection())
            {
                try
                {
                    string sql = @"SELECT p.* FROM products p 
                                   JOIN product_categories c ON p.category_id = c.category_id 
                                   WHERE c.main_group = 'ชุดเมล็ดข้าวปลูก'";

                    if (!string.IsNullOrEmpty(subFilter) && subFilter != "ทั้งหมด") sql += " AND c.category_name = @sub";
                    if (!string.IsNullOrEmpty(keyword)) sql += " AND (p.product_name LIKE @key OR p.description LIKE @key)";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@sub", subFilter);
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);
                    DisplayProducts(dt, PlantProducts); 
                }
                finally { db.CloseConnection(); }
            }
        }

        private void PlantFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}