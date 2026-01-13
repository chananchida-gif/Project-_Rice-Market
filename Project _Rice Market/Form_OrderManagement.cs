using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_OrderManagement : Form
    {
        private ricedatabase db = new ricedatabase();
        private bool isEditing = false; // สำหรับตรวจสอบโหมดแก้ไข

        public Form_OrderManagement()
        {
            InitializeComponent();
            SetupDataGridViewMapping();
            InitializeOrderForm();
        }

        private void SetupDataGridViewMapping()
        {
            // ตั้งค่าการผูกข้อมูลตารางซ้าย
            dgvOrderList.AutoGenerateColumns = false;
            try
            {
                dgvOrderList.Columns["ColOrderID"].DataPropertyName = "Order_ID";
                dgvOrderList.Columns["ColCustomerName"].DataPropertyName = "Customer";
                dgvOrderList.Columns["ColDate"].DataPropertyName = "Order_Date";
                dgvOrderList.Columns["ColTotal"].DataPropertyName = "Total_Amount";
                dgvOrderList.Columns["ColStatus"].DataPropertyName = "Status";
                dgvOrderList.Columns["ColPaymentStatus"].DataPropertyName = "Payment_Status";
            }
            catch { }

            // ตั้งค่าการผูกข้อมูลตารางขวา
            dgvOrderDetails.AutoGenerateColumns = false;
            try
            {
                dgvOrderDetails.Columns[0].DataPropertyName = "product_name";
                dgvOrderDetails.Columns[1].DataPropertyName = "price_at_order";
                dgvOrderDetails.Columns[2].DataPropertyName = "quantity";
                dgvOrderDetails.Columns[3].DataPropertyName = "subtotal";
            }
            catch { }
        }

        private void InitializeOrderForm()
        {
            // ตั้งค่าตัวเลือกสถานะ
            string[] statuses = { "ทั้งหมด", "รอชำระเงิน", "รอตรวจสอบ", "กำลังจัดส่ง", "จัดส่งแล้ว", "ยกเลิก" };
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(statuses);
            cmbStatusFilter.SelectedIndex = 0;

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(statuses.Skip(1).ToArray());
            comboBox1.Enabled = false;

            // ผูก Event
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadOrderList(txtSearchOrder.Text, cmbStatusFilter.Text);
            txtSearchOrder.TextChanged += (s, e) => LoadOrderList(txtSearchOrder.Text, cmbStatusFilter.Text);

            // เชื่อม Event ตาราง
            dgvOrderList.CellClick += dgvOrderList_CellClick;
            dgvOrderList.CellFormatting += dgvOrderList_CellFormatting;

            LoadOrderList();
        }

        // 1. โหลดรายการออเดอร์ (แก้ไขให้ Refresh หน้าจอ 100%)
        private void LoadOrderList(string searchKeyword = "", string statusFilter = "")
        {
            string sql = @"
                SELECT o.order_id AS 'Order_ID', 
                       CONCAT(IFNULL(c.first_name,''), ' ', IFNULL(c.last_name,'')) AS 'Customer', 
                       o.order_date AS 'Order_Date', o.total_amount AS 'Total_Amount', o.status AS 'Status',
                       CASE WHEN o.payment_proof_image IS NOT NULL AND o.payment_proof_image != '' 
                            THEN 'ชำระเงินแล้ว' ELSE 'รอชำระเงิน' END AS 'Payment_Status'
                FROM orders o LEFT JOIN customers c ON o.user_id = c.user_id WHERE 1=1";

            if (!string.IsNullOrEmpty(searchKeyword))
                sql += " AND (o.order_id LIKE @search OR c.first_name LIKE @search OR c.last_name LIKE @search) ";
            if (statusFilter != "ทั้งหมด" && !string.IsNullOrEmpty(statusFilter))
                sql += " AND o.status = @statusFilter ";

            sql += " ORDER BY o.order_date DESC";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");
                    cmd.Parameters.AddWithValue("@statusFilter", statusFilter);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ⭐️ ล้าง DataSource เก่าก่อน เพื่อให้ตารางอัปเดตรายการที่ถูกลบทันที ⭐️
                    dgvOrderList.DataSource = null;
                    dgvOrderList.DataSource = dt;
                    SetupDataGridViewMapping(); // ผูกชื่อคอลัมน์กลับเข้าไปใหม่
                    dgvOrderList.ClearSelection();
                }
                finally { db.CloseConnection(); }
            }
        }

        private void dgvOrderList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isEditing)
            {
                // ดึง ID ผ่านชื่อคอลัมน์เพื่อความแม่นยำ
                int id = Convert.ToInt32(dgvOrderList.Rows[e.RowIndex].Cells["ColOrderID"].Value);
                LoadOrderDetails(id);
            }
        }

        private void LoadOrderDetails(int orderId)
        {
            string sqlItems = @"SELECT p.product_name, d.price_at_order, d.quantity, (d.price_at_order * d.quantity) AS subtotal 
                                FROM order_details d JOIN products p ON d.product_id = p.product_id WHERE d.order_id = @id";
            string sqlSum = @"SELECT CONCAT(IFNULL(c.first_name,''), ' ', IFNULL(c.last_name,'')) as full_name, o.order_date, o.status, o.total_amount,
                                     CASE WHEN o.payment_proof_image != '' THEN 'ชำระเงินแล้ว' ELSE 'รอชำระเงิน' END as p_status
                              FROM orders o LEFT JOIN customers c ON o.user_id = c.user_id WHERE o.order_id = @id";

            if (db.OpenConnection())
            {
                try
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(sqlItems, db.GetConnection());
                    da.SelectCommand.Parameters.AddWithValue("@id", orderId);
                    DataTable dt = new DataTable(); da.Fill(dt);
                    dgvOrderDetails.DataSource = dt;

                    MySqlCommand cmd = new MySqlCommand(sqlSum, db.GetConnection());
                    cmd.Parameters.AddWithValue("@id", orderId);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblCustomerNameDetail.Text = "ชื่อลูกค้า : " + r["full_name"];
                            lblOrderDateDetail.Text = "วันที่สั่ง : " + Convert.ToDateTime(r["order_date"]).ToString("dd/MM/yyyy");
                            lblTotalAmountDetail.Text = "ยอดรวม : " + Convert.ToDecimal(r["total_amount"]).ToString("N2") + " บ.";
                            lblPaymentStatusDetail.Text = r["p_status"].ToString();
                            lblPaymentStatusDetail.ForeColor = r["p_status"].ToString() == "ชำระเงินแล้ว" ? Color.Green : Color.Red;
                            comboBox1.Text = r["status"].ToString();
                        }
                    }
                }
                finally { db.CloseConnection(); }
            }
        }

        // 2. ปุ่มยกเลิก (ลบ) ออเดอร์ (แก้ไขให้ล้างหน้าจอครบถ้วน)
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvOrderList.CurrentRow.Cells["ColOrderID"].Value);

            if (MessageBox.Show($"ยืนยันการลบออเดอร์ ID: {id} ออกจากระบบถาวร?", "คำเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (db.OpenConnection())
                {
                    try
                    {
                        // ลบจาก DB
                        new MySqlCommand("DELETE FROM order_details WHERE order_id=" + id, db.GetConnection()).ExecuteNonQuery();
                        new MySqlCommand("DELETE FROM orders WHERE order_id=" + id, db.GetConnection()).ExecuteNonQuery();

                        MessageBox.Show("ลบออเดอร์เรียบร้อยแล้ว");

                        // ⭐️ ขั้นตอนรีเฟรชหน้าจอทั้งหมด ⭐️
                        LoadOrderList(txtSearchOrder.Text, cmbStatusFilter.Text); // โหลดรายการซ้ายใหม่
                        ClearRightPanel(); // ล้างข้อมูลขวา
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    finally { db.CloseConnection(); }
                }
            }
        }

        private void ClearRightPanel()
        {
            dgvOrderDetails.DataSource = null;
            lblCustomerNameDetail.Text = "ชื่อลูกค้า :";
            lblOrderDateDetail.Text = "วันที่สั่ง :";
            lblTotalAmountDetail.Text = "ยอดรวม :";
            lblPaymentStatusDetail.Text = "";
            comboBox1.SelectedIndex = -1;
        }

        // 3. ปุ่มแก้ไขออเดอร์
        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvOrderList.CurrentRow.Cells["ColOrderID"].Value);
            if (!isEditing)
            {
                isEditing = true; btnEditOrder.Text = "บันทึกข้อมูล"; btnEditOrder.BackColor = Color.LightGreen;
                dgvOrderDetails.ReadOnly = false; comboBox1.Enabled = true;
            }
            else
            {
                if (MessageBox.Show("บันทึกการแก้ไขสถานะ?", "ยืนยัน", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (db.OpenConnection())
                    {
                        try
                        {
                            MySqlCommand cmd = new MySqlCommand("UPDATE orders SET status=@st WHERE order_id=@id", db.GetConnection());
                            cmd.Parameters.AddWithValue("@st", comboBox1.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("อัปเดตสถานะสำเร็จ");
                        }
                        finally { db.CloseConnection(); }
                    }
                }
                isEditing = false; btnEditOrder.Text = "แก้ไขออเดอร์"; btnEditOrder.BackColor = Color.White;
                dgvOrderDetails.ReadOnly = true; comboBox1.Enabled = false;
                LoadOrderList(txtSearchOrder.Text, cmbStatusFilter.Text);
                LoadOrderDetails(id);
            }
        }

        private void dgvOrderList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOrderList.Columns[e.ColumnIndex].Name == "ColStatus" && e.Value != null)
            {
                string s = e.Value.ToString();
                if (s == "รอชำระเงิน") e.CellStyle.ForeColor = Color.OrangeRed;
                else if (s == "รอตรวจสอบ") e.CellStyle.ForeColor = Color.Blue;
                else if (s == "กำลังจัดส่ง") e.CellStyle.ForeColor = Color.DarkCyan;
                else if (s == "จัดส่งแล้ว") e.CellStyle.ForeColor = Color.Green;
                else if (s == "ยกเลิก") e.CellStyle.ForeColor = Color.Red;
            }
            if (dgvOrderList.Columns[e.ColumnIndex].Name == "ColPaymentStatus" && e.Value != null)
                e.CellStyle.ForeColor = e.Value.ToString() == "ชำระเงินแล้ว" ? Color.Green : Color.Red;
        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.CurrentRow == null) { MessageBox.Show("กรุณาเลือกออเดอร์ก่อนครับ"); return; }

            try
            {
                // 1. ดึงข้อมูลพื้นฐาน
                string id = dgvOrderList.CurrentRow.Cells["ColOrderID"].Value.ToString();
                string cust = lblCustomerNameDetail.Text.Replace("ชื่อลูกค้า : ", "").Trim();
                string date = lblOrderDateDetail.Text.Replace("วันที่สั่ง : ", "").Trim();
                string total = lblTotalAmountDetail.Text.Replace("ยอดรวม : ", "").Replace(" บ.", "").Trim();

                // 2. เตรียมสินค้าใส่ DataTable
                DataTable dtItems = new DataTable();
                dtItems.Columns.Add("name"); dtItems.Columns.Add("price"); dtItems.Columns.Add("qty");
                foreach (DataGridViewRow r in dgvOrderDetails.Rows)
                    if (r.Cells[0].Value != null) dtItems.Rows.Add(r.Cells[0].Value, r.Cells[1].Value, r.Cells[2].Value);

                // 3. เปิดหน้าใบเสร็จ (ซ่อนไว้) และสั่งเซฟเป็น PDF
                Form_Receipt receipt = new Form_Receipt(id, cust, date, dtItems, total);
                receipt.StartPosition = FormStartPosition.Manual;
                receipt.Location = new Point(-2000, -2000); // ย้ายออกนอกจอ
                receipt.Show();

                receipt.ExportToPDF(); // จะเด้งหน้าต่างให้บันทึกไฟล์
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}