using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class OrderHistoryItem : UserControl
    {
        public int OrderId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public event EventHandler OnPayClick;
        public event EventHandler OnReviewClick;
        private DataRow rowData;

        public OrderHistoryItem(DataRow row)
        {
            InitializeComponent();
            this.rowData = row;
            this.OrderId = Convert.ToInt32(row["order_id"]);
            this.TotalAmount = Convert.ToDecimal(row["total_amount"]);

            // 1. แสดงข้อมูลพื้นฐาน
            lblOrderId.Text = "# " + OrderId;
            lblDate.Text = Convert.ToDateTime(row["order_date"]).ToString("dd/MM/yyyy HH:mm");
            lblTotal.Text = string.Format("{0:N2} บาท", TotalAmount);

            // 2. แสดงสถานะและตั้งสี (แก้ปัญหาสถานะไม่ขึ้น)
            UpdateStatusUI(row["status"].ToString());

            // 3. จัดการปุ่มเริ่มต้น
            btnPayNow.Visible = false;
            btnReview.Visible = false;
            btnReceipt.Visible = false;

            // ตรวจสอบเงื่อนไขการโชว์ปุ่มใบเสร็จ
            string status = lblStatus.Text;
            bool hasSlip = row.Table.Columns.Contains("payment_proof_image") &&
                           row["payment_proof_image"] != DBNull.Value &&
                           !string.IsNullOrEmpty(row["payment_proof_image"].ToString());

            if (status == "ชำระเงินแล้ว" || status == "จัดส่งแล้ว" || status == "รีวิวแล้ว" || hasSlip)
            {
                btnReceipt.Visible = true;
            }
        }

        // ฟังก์ชันช่วยอัปเดตสีและตำแหน่งสถานะ
        private void UpdateStatusUI(string status)
        {
            lblStatus.Text = status;
            lblStatus.Visible = true;
            lblStatus.BringToFront(); // ป้องกันโดนทับ

            switch (status)
            {
                case "รอชำระเงิน": lblStatus.ForeColor = Color.OrangeRed; break;
                case "จัดส่งแล้ว": lblStatus.ForeColor = Color.Green; break;
                case "รีวิวแล้ว": lblStatus.ForeColor = Color.Gray; break;
                case "ชำระเงินแล้ว": lblStatus.ForeColor = Color.Blue; break;
                default: lblStatus.ForeColor = Color.Black; break;
            }
        }

        // เรียกใช้หลังรีวิวเสร็จ เพื่ออัปเดต UI ทันที
        public void SetAsReviewed()
        {
            UpdateStatusUI("รีวิวแล้ว");
            btnReview.Visible = false;
            btnReceipt.Visible = true; // มั่นใจว่าปุ่มใบเสร็จยังแสดงอยู่
        }

        public void ShowPayButton(bool show) { btnPayNow.Visible = show; }
        public void ShowReviewButton(bool show)
        {
            // ถ้าสถานะเป็นรีวิวแล้ว จะไม่โชว์ปุ่มรีวิวอีก
            btnReview.Visible = (lblStatus.Text == "รีวิวแล้ว") ? false : show;
        }

        private void btnPayNow_Click(object sender, EventArgs e) { OnPayClick?.Invoke(this, EventArgs.Empty); }
        private void btnReview_Click(object sender, EventArgs e) { OnReviewClick?.Invoke(this, EventArgs.Empty); }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            ricedatabase db = new ricedatabase();
            if (db.OpenConnection())
            {
                try
                {
                    string sql = "SELECT p.product_name, d.price_at_order, d.quantity FROM order_details d JOIN products p ON d.product_id = p.product_id WHERE d.order_id = @oid";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@oid", OrderId);
                    DataTable dtItems = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dtItems);

                    Form_Receipt frm = new Form_Receipt(OrderId.ToString(), UserSession.UserName, rowData["order_date"].ToString(), dtItems, TotalAmount.ToString());
                    frm.Opacity = 0; frm.Show(); Application.DoEvents();
                    frm.ExportToPDF(); frm.Close();
                    MessageBox.Show("ดาวน์โหลดใบเสร็จเรียบร้อย (PDF)");
                }
                finally { db.CloseConnection(); }
            }
        }
    }
}