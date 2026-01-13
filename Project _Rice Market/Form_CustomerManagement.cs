using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Project__Rice_Market
{
    public partial class Form_CustomerManagement : Form
    {
        // การเชื่อมต่อสำหรับ XAMPP (ตรวจสอบชื่อ Database ให้ตรงกับของคุณ)
        private string connString = "Server=localhost;Database=rice_shop_db;Uid=root;Pwd=;Charset=utf8;";

        public Form_CustomerManagement()
        {
            InitializeComponent();
            SetupDataGridViews();
            SetReadOnlyState();
            LoadCustomerData();

            // ผูก Event
            this.txtSearchCustomer.TextChanged += new EventHandler(this.txtSearchCustomer_TextChanged);
            this.dgvCustomerList.CellClick += new DataGridViewCellEventHandler(this.dgvCustomerList_CellClick);
        }

        private void SetupDataGridViews()
        {
            // --- 1. ตารางรายชื่อลูกค้า (ซ้าย) ---
            dgvCustomerList.AutoGenerateColumns = false;
            try
            {
                // แมพชื่อให้ตรงกับตาราง customers
                if (dgvCustomerList.Columns.Contains("ColCustomerID")) dgvCustomerList.Columns["ColCustomerID"].DataPropertyName = "ID";
                if (dgvCustomerList.Columns.Count > 1) dgvCustomerList.Columns[1].DataPropertyName = "CustomerName";
                if (dgvCustomerList.Columns.Count > 2) dgvCustomerList.Columns[2].DataPropertyName = "Phone";
                if (dgvCustomerList.Columns.Count > 3) dgvCustomerList.Columns[3].DataPropertyName = "Email";
                if (dgvCustomerList.Columns.Count > 4) dgvCustomerList.Columns[4].DataPropertyName = "OrderCount";
            }
            catch { }

            // --- 2. ตารางประวัติออเดอร์ (ขวา) ---
            dgvCustomerOrders.AutoGenerateColumns = false;
            try
            {
                // ⭐️ แมพชื่อคอลัมน์ใน Grid (Col...) ให้ตรงกับชื่อใน SQL (order_...)
                if (dgvCustomerOrders.Columns.Contains("ColOrderID"))
                    dgvCustomerOrders.Columns["ColOrderID"].DataPropertyName = "order_id";

                if (dgvCustomerOrders.Columns.Contains("ColOrderDate"))
                    dgvCustomerOrders.Columns["ColOrderDate"].DataPropertyName = "order_date";

                if (dgvCustomerOrders.Columns.Contains("ColOrderTotal"))
                    dgvCustomerOrders.Columns["ColOrderTotal"].DataPropertyName = "total_amount";

                if (dgvCustomerOrders.Columns.Contains("ColOrderStatus"))
                    dgvCustomerOrders.Columns["ColOrderStatus"].DataPropertyName = "status";

                // ตั้งค่ารูปแบบการแสดงผล
                dgvCustomerOrders.Columns["ColOrderTotal"].DefaultCellStyle.Format = "N2";
                dgvCustomerOrders.Columns["ColOrderDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            catch (Exception ex)
            {
                MessageBox.Show("พบข้อผิดพลาดในการตั้งชื่อคอลัมน์: " + ex.Message);
            }
        }

        private void SetReadOnlyState()
        {
            txtCustomerName.ReadOnly = true;
            txtCustomerAddress.ReadOnly = true;
            txtCustomerPhone.ReadOnly = true;
            txtCustomerEmail.ReadOnly = true;

            dgvCustomerList.ReadOnly = true;
            dgvCustomerList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomerOrders.ReadOnly = true;
        }

        private void LoadCustomerData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT c.customer_id AS 'ID', 
                               CONCAT(IFNULL(c.first_name,''), ' ', IFNULL(c.last_name,'')) AS 'CustomerName', 
                               IFNULL(c.phone_number, '-') AS 'Phone', 
                               IFNULL(c.email, '-') AS 'Email', 
                               (SELECT COUNT(*) FROM orders o WHERE o.user_id = c.user_id) AS 'OrderCount'
                        FROM customers c";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCustomerList.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Load Customers: " + ex.Message); }
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            if (dgvCustomerList.DataSource is DataTable dt)
            {
                string filter = txtSearchCustomer.Text.Trim().Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format("CustomerName LIKE '%{0}%' OR Phone LIKE '%{0}%'", filter);
            }
        }

        private void dgvCustomerList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // ดึง ID ลูกค้าจากคอลัมน์แรก
                object val = dgvCustomerList.Rows[e.RowIndex].Cells[0].Value;
                if (val != null && val != DBNull.Value)
                {
                    LoadCustomerDetails(Convert.ToInt32(val));
                }
            }
        }

        private void LoadCustomerDetails(int customerID)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    // 1. ดึงข้อมูลพื้นฐานลูกค้า
                    string sqlCust = "SELECT first_name, last_name, email, phone_number, user_id FROM customers WHERE customer_id = @id";
                    MySqlCommand cmd = new MySqlCommand(sqlCust, conn);
                    cmd.Parameters.AddWithValue("@id", customerID);

                    int currentUserId = 0;
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtCustomerName.Text = $"{reader["first_name"]} {reader["last_name"]}";
                            txtCustomerEmail.Text = reader["email"].ToString();
                            txtCustomerPhone.Text = reader["phone_number"].ToString();
                            currentUserId = reader["user_id"] != DBNull.Value ? Convert.ToInt32(reader["user_id"]) : 0;
                        }
                    }

                    // 2. ดึงประวัติออเดอร์ (อ้างอิงตาม user_id)
                    if (currentUserId > 0)
                    {
                        // ดึงออเดอร์ทั้งหมด
                        string sqlOrders = "SELECT order_id, order_date, total_amount, status, shipping_address FROM orders WHERE user_id = @uid ORDER BY order_date DESC";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(sqlOrders, conn);
                        adapter.SelectCommand.Parameters.AddWithValue("@uid", currentUserId);
                        DataTable dtOrders = new DataTable();
                        adapter.Fill(dtOrders);

                        // แสดงที่อยู่จากออเดอร์ล่าสุด
                        if (dtOrders.Rows.Count > 0)
                        {
                            txtCustomerAddress.Text = dtOrders.Rows[0]["shipping_address"]?.ToString() ?? "ไม่มีข้อมูลที่อยู่";
                            dgvCustomerOrders.DataSource = dtOrders;
                        }
                        else
                        {
                            txtCustomerAddress.Text = "ยังไม่เคยระบุที่อยู่จัดส่ง";
                            dgvCustomerOrders.DataSource = null;
                        }
                    }
                    else
                    {
                        txtCustomerAddress.Text = "ลูกค้าคนนี้ไม่มีบัญชีผู้ใช้ในระบบ";
                        dgvCustomerOrders.DataSource = null;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Detail: " + ex.Message); }
        }
    }
}