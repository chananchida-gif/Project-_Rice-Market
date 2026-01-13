using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_Reports : Form
    {
        // ใช้คลาสเชื่อมต่อฐานข้อมูลของคุณ
        private ricedatabase db = new ricedatabase();

        public Form_Reports()
        {
            InitializeComponent();
            SetupReportUI();
        }

        private void SetupReportUI()
        {
            // 1. ตั้งค่ารายการช่วงเวลาแบบละเอียด
            cmbReportPeriod.Items.Clear();
            cmbReportPeriod.Items.Add("กำหนดเอง");
            cmbReportPeriod.Items.Add("วันนี้");
            cmbReportPeriod.Items.Add("เมื่อวาน");
            cmbReportPeriod.Items.Add("7 วันที่ผ่านมา");
            cmbReportPeriod.Items.Add("30 วันที่ผ่านมา");
            cmbReportPeriod.Items.Add("เดือนนี้");
            cmbReportPeriod.Items.Add("เดือนที่แล้ว");
            cmbReportPeriod.Items.Add("ปีนี้");
            cmbReportPeriod.Items.Add("ปีที่แล้ว");

            cmbReportPeriod.SelectedIndex = 0; // เริ่มที่ "กำหนดเอง"

            // 2. ตั้งค่า DataGridView และ TextBox เริ่มต้น
            dataGridView1.AutoGenerateColumns = false;
            txtTotalSales.ReadOnly = true;
            txtTotalBills.ReadOnly = true;
            txtNetProfit.ReadOnly = true;
        }

        private void Form_Reports_Load(object sender, EventArgs e)
        {
            // โหลดรายงานเริ่มต้นทันทีที่เปิดหน้า
            btnRunSalesReport.PerformClick();
            btnRunBestSeller.PerformClick();
        }

        // =================================================================================
        // ส่วนที่ 1: รายงานยอดขายรวม (Tab ยอดขายรวม)
        // =================================================================================

        private void btnRunSalesReport_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStartDate.Value.Date;
            DateTime end = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1); // ครอบคลุมถึง 23:59:59

            if (start > end)
            {
                MessageBox.Show("วันที่เริ่มต้นต้องไม่เกินวันที่สิ้นสุด", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (db.OpenConnection())
            {
                try
                {
                    // 1. SQL ดึงยอดขายรวมและจำนวนบิล (ไม่นับรายการที่ยกเลิก)
                    string sqlSum = @"SELECT SUM(total_amount) as Sales, COUNT(order_id) as Bills 
                                    FROM orders 
                                    WHERE order_date BETWEEN @s AND @e AND status != 'ยกเลิก'";

                    // 2. SQL ดึงกำไรสุทธิ (อ้างอิงจากต้นทุน cost_at_order ในตาราง order_details)
                    string sqlProfit = @"SELECT SUM(d.quantity * (d.price_at_order - d.cost_at_order)) as NetProfit 
                                       FROM order_details d 
                                       JOIN orders o ON d.order_id = o.order_id 
                                       WHERE o.order_date BETWEEN @s AND @e AND o.status != 'ยกเลิก'";

                    decimal totalSales = 0;
                    int totalBills = 0;
                    decimal netProfit = 0;

                    // ดึงยอดรวมและจำนวนบิล
                    MySqlCommand cmdSum = new MySqlCommand(sqlSum, db.GetConnection());
                    cmdSum.Parameters.AddWithValue("@s", start);
                    cmdSum.Parameters.AddWithValue("@e", end);

                    using (MySqlDataReader r = cmdSum.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            totalSales = r["Sales"] != DBNull.Value ? Convert.ToDecimal(r["Sales"]) : 0;
                            totalBills = r["Bills"] != DBNull.Value ? Convert.ToInt32(r["Bills"]) : 0;
                        }
                    }

                    // ดึงกำไรสุทธิ
                    MySqlCommand cmdProfit = new MySqlCommand(sqlProfit, db.GetConnection());
                    cmdProfit.Parameters.AddWithValue("@s", start);
                    cmdProfit.Parameters.AddWithValue("@e", end);
                    object profitResult = cmdProfit.ExecuteScalar();
                    netProfit = profitResult != DBNull.Value ? Convert.ToDecimal(profitResult) : 0;

                    // อัปเดต UI
                    txtTotalSales.Text = totalSales.ToString("N2") + " บาท";
                    txtTotalBills.Text = totalBills.ToString("N0");
                    txtNetProfit.Text = netProfit.ToString("N2") + " บาท";

                    // ตกแต่งสีตัวเลขกำไร (เขียว=กำไร, แดง=ขาดทุน)
                    txtNetProfit.ForeColor = netProfit >= 0 ? Color.Green : Color.Red;
                }
                catch (Exception ex) { MessageBox.Show("Error Loading Sales Data: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // =================================================================================
        // ส่วนที่ 2: รายงานสินค้าขายดี (Tab สินค้าขายดี)
        // =================================================================================

        private void btnRunBestSeller_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStartDate.Value.Date;
            DateTime end = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
            int topLimit = (int)nudTopN.Value;

            if (db.OpenConnection())
            {
                try
                {
                    // SQL ดึงสินค้าขายดี เรียงตามจำนวนชิ้นที่ขายได้มากที่สุด
                    string sql = @"SELECT p.product_id, p.product_name, 
                                   SUM(d.quantity) as total_qty, 
                                   SUM(d.quantity * d.price_at_order) as total_revenue
                                   FROM order_details d 
                                   JOIN products p ON d.product_id = p.product_id 
                                   JOIN orders o ON d.order_id = o.order_id 
                                   WHERE o.order_date BETWEEN @s AND @e AND o.status != 'ยกเลิก' 
                                   GROUP BY p.product_id 
                                   ORDER BY total_qty DESC LIMIT @limit";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@s", start);
                    cmd.Parameters.AddWithValue("@e", end);
                    cmd.Parameters.AddWithValue("@limit", topLimit);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ล้างข้อมูลตารางเก่าและเพิ่มแถวใหม่เพื่อใส่ "อันดับ"
                    dataGridView1.Rows.Clear();
                    int rank = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        // เติมข้อมูลลงตารางตามชื่อ Name ที่ตั้งไว้ใน Designer (Rank, ID, ProductName, QuantitySold, TotalSales)
                        dataGridView1.Rows.Add(
                            rank++,                                     // อันดับ
                            row["product_id"].ToString(),               // รหัสสินค้า
                            row["product_name"].ToString(),             // ชื่อสินค้า
                            Convert.ToInt32(row["total_qty"]),          // จำนวนที่ขายได้
                            Convert.ToDecimal(row["total_revenue"]).ToString("N2") // ยอดขายรวมสินค้าตัวนี้
                        );
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error Loading Best Sellers: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        // =================================================================================
        // ส่วนเสริม: ฟังก์ชันช่วยจัดการช่วงเวลาด่วน (ComboBox)
        // =================================================================================

        private void cmbReportPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Today;
            string choice = cmbReportPeriod.SelectedItem.ToString();

            switch (choice)
            {
                case "วันนี้":
                    dtpStartDate.Value = now;
                    dtpEndDate.Value = now;
                    break;
                case "เมื่อวาน":
                    dtpStartDate.Value = now.AddDays(-1);
                    dtpEndDate.Value = now.AddDays(-1);
                    break;
                case "7 วันที่ผ่านมา":
                    dtpStartDate.Value = now.AddDays(-7);
                    dtpEndDate.Value = now;
                    break;
                case "30 วันที่ผ่านมา":
                    dtpStartDate.Value = now.AddDays(-30);
                    dtpEndDate.Value = now;
                    break;
                case "เดือนนี้":
                    dtpStartDate.Value = new DateTime(now.Year, now.Month, 1);
                    dtpEndDate.Value = now;
                    break;
                case "เดือนที่แล้ว":
                    DateTime firstOfLastMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                    dtpStartDate.Value = firstOfLastMonth;
                    dtpEndDate.Value = firstOfLastMonth.AddMonths(1).AddDays(-1);
                    break;
                case "ปีนี้":
                    dtpStartDate.Value = new DateTime(now.Year, 1, 1);
                    dtpEndDate.Value = now;
                    break;
                case "ปีที่แล้ว":
                    // ⭐️ 1 มกราคม ปีก่อน ถึง 31 ธันวาคม ปีก่อน ⭐️
                    dtpStartDate.Value = new DateTime(now.Year - 1, 1, 1);
                    dtpEndDate.Value = new DateTime(now.Year - 1, 12, 31);
                    break;
                case "กำหนดเอง":
                    return;
            }

            // เมื่อเปลี่ยนวันที่เสร็จ ให้สั่งดึงรายงานใหม่ทันที
            btnRunSalesReport.PerformClick();
            btnRunBestSeller.PerformClick();
        }
    }
}