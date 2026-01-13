using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.IO;
using System.Windows.Forms;
//

namespace Project__Rice_Market
{
    public partial class Page_OrderDetail : Form
    {
        private ricedatabase db = new ricedatabase();
        private int _orderId;

        
        public Page_OrderDetail()
        {
            InitializeComponent();
        }

        
        public Page_OrderDetail(int orderId) : this() 
        {
            
            _orderId = orderId;
            this.Text = $"รายละเอียดคำสั่งซื้อ #{orderId}";
            
            SetupDataGridView();
        }

        
        private void SetupDataGridView()
        {
            // ป้องกันการแก้ไขข้อมูล
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Page_OrderDetail_Load(object sender, EventArgs e)
        {
            LoadOrderHeaderDetails();
            LoadOrderLineItems();
        }

        private void LoadOrderHeaderDetails()
        {
            if (db.OpenConnection())
            {
                try
                {
                   
                    string sql = @"
                        SELECT 
                            o.order_date, 
                            o.total_amount, 
                            o.status, 
                            u.fullname 
                        FROM orders o
                        INNER JOIN users u ON o.user_id = u.user_id
                        WHERE o.order_id = @orderId";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@orderId", _orderId); 

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        DateTime orderDate = reader.GetDateTime("order_date");
                        decimal totalAmount = reader.GetDecimal("total_amount");
                        string status = reader.GetString("status");
                        string customerName = reader.GetString("fullname");

                        
                        lblOrderInfo.Text = $"รหัสคำสั่งซื้อ: {_orderId}\n" +
                                            $"ลูกค้า: {customerName}\n" +
                                            $"วันที่สั่ง: {orderDate:yyyy-MM-dd HH:mm}\n" +
                                            $"สถานะ: {status}\n" +
                                            $"ยอดรวม: {totalAmount:N2} บาท";
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading order header: " + ex.Message, "Database Error");
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        private void LoadOrderLineItems()
        {
            if (db.OpenConnection())
            {
                try
                {
                    // Query ดึงรายการสินค้าในคำสั่งซื้อนั้น
                    string sql = @"
                        SELECT 
                            p.product_name, 
                            od.quantity, 
                            od.price_per_unit, 
                            (od.quantity * od.price_per_unit) AS sub_total
                        FROM order_details od
                        INNER JOIN products p ON od.product_id = p.product_id
                        WHERE od.order_id = @orderId";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@orderId", _orderId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                 
                    dgvOrderDetails.DataSource = dt;

                    
                    dgvOrderDetails.Columns["product_name"].HeaderText = "สินค้า";
                    dgvOrderDetails.Columns["quantity"].HeaderText = "จำนวน";
                    dgvOrderDetails.Columns["price_per_unit"].HeaderText = "ราคาต่อหน่วย";
                    dgvOrderDetails.Columns["sub_total"].HeaderText = "ราคารวม";

                    // ตั้งค่า Format
                    dgvOrderDetails.Columns["price_per_unit"].DefaultCellStyle.Format = "N2";
                    dgvOrderDetails.Columns["sub_total"].DefaultCellStyle.Format = "N2";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading order line items: " + ex.Message, "Database Error");
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            
            Page1_form mainForm = Application.OpenForms.OfType<Page1_form>().FirstOrDefault();
            mainForm?.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void lblOrderInfo_Click(object sender, EventArgs e)
        {

        }
    }
}