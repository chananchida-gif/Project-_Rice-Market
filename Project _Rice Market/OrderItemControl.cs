using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Project__Rice_Market
{
    public partial class OrderItemControl : UserControl
    {
        public OrderItemControl()
        {
            InitializeComponent();
        }
        public OrderItemControl(DataRow orderData, string orderStatus)
        {
            InitializeComponent();

            // 1. นำข้อมูลจาก DataRow ไปแสดงผล
            DisplayOrderDetails(orderData);

            // 2. จัดการกับปุ่มดำเนินการตามสถานะที่ได้รับมา
            SetupActionButton(orderStatus);
        }
        private void DisplayOrderDetails(DataRow data)
        {
            try
            {
                // **TODO: ตรวจสอบชื่อคอลัมน์ในตาราง 'orders' ของคุณ**
                lblOrderId.Text = $"Order ID: {data["order_id"]}";
                lblOrderDate.Text = $"Date: {Convert.ToDateTime(data["order_date"]).ToShortDateString()}";
                lblTotalAmount.Text = $"Total: ฿{data["total_amount"]:N2}";
            }
            catch (Exception ex)
            {
                // จัดการ Error หากชื่อคอลัมน์ใน DB ไม่ถูกต้อง
                lblOrderId.Text = "Error: Invalid Data";
            }
        }
        private void SetupActionButton(string status)
        {
            // ซ่อนปุ่มเริ่มต้น
            btnAction.Visible = true;

            if (status == "PENDING")
            {
                btnAction.Text = "ชำระเงิน";
                btnAction.Click += BtnPay_Click; // ผูก Event สำหรับชำระเงิน
            }
            else if (status == "SHIPPING")
            {
                btnAction.Text = "รับพัสดุ";
                btnAction.Click += BtnReceive_Click; // ผูก Event สำหรับรับพัสดุ
            }
            else if (status == "DELIVERED")
            {
                btnAction.Text = "ให้คะแนน";
                btnAction.Click += BtnReview_Click; // ผูก Event สำหรับให้คะแนน
            }
            else
            {
                btnAction.Visible = false;
            }
        }
        private void BtnPay_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"เปิดหน้าชำระเงินสำหรับ Order ID: {lblOrderId.Text}");
            // TODO: โค้ดเปิด Form ชำระเงิน
        }
        private void BtnReceive_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"ยืนยันการรับสินค้าสำหรับ Order ID: {lblOrderId.Text}");
            // TODO: โค้ด Update สถานะใน DB เป็น 'RECEIVED'
        }
        private void BtnReview_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"เปิดหน้าให้คะแนนสำหรับ Order ID: {lblOrderId.Text}");
            // TODO: โค้ดเปิด RatingControl หรือหน้าให้คะแนน
        }
        private void btnAction_Click(object sender, EventArgs e)
        {

        }
    }
}
