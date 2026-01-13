using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_ReviewProduct : Form
    {
        private ricedatabase db = new ricedatabase();
        private int _orderId;
        private DataTable dtProducts;

        public Form_ReviewProduct(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            // ผูก Event ใน Constructor เลย
            this.Load += Form_ReviewProduct_Load;
            if (cmbProducts != null)
                cmbProducts.SelectedIndexChanged += cmbProducts_SelectedIndexChanged;
        }

        private void Form_ReviewProduct_Load(object sender, EventArgs e)
        {
            if (lblOrderInfo != null) lblOrderInfo.Text = "รีวิวสำหรับคำสั่งซื้อ: #" + _orderId;
            if (cmbRating != null && cmbRating.Items.Count > 0) cmbRating.SelectedIndex = 4;

            LoadOrderItems();
        }

        private void LoadOrderItems()
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = @"SELECT p.product_id, p.product_name, p.image_path 
                                   FROM order_details od 
                                   JOIN products p ON od.product_id = p.product_id 
                                   WHERE od.order_id = @oid";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@oid", _orderId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    dtProducts = new DataTable();
                    da.Fill(dtProducts);

                    if (dtProducts.Rows.Count > 0)
                    {
                        cmbProducts.DataSource = dtProducts;
                        cmbProducts.DisplayMember = "product_name";
                        cmbProducts.ValueMember = "product_id";
                    }
                    else
                    {
                        // ⭐️ แก้ไข: แจ้งเตือนแต่ไม่ต้องสั่ง Close() ทันที เพื่อไม่ให้หน้าหลักค้าง
                        MessageBox.Show("ไม่พบรายการสินค้าที่สามารถรีวิวได้ในออเดอร์นี้", "แจ้งเตือน");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error Loading Items: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem != null && cmbProducts.SelectedItem is DataRowView selectedRow)
            {
                string imgPath = selectedRow["image_path"].ToString();
                LoadImageToPictureBox(imgPath);
            }
        }

        private void LoadImageToPictureBox(string fileName)
        {
            if (pbProductImage == null) return;
            pbProductImage.Image = null;
            if (string.IsNullOrEmpty(fileName)) return;

            try
            {
                string cleanFileName = fileName.Replace("\"", "").Trim();
                // ปรับให้หาได้ทั้งใน ProductImages และโฟลเดอร์หลัก
                string fullPath = Path.Combine(Application.StartupPath, "ProductImages", cleanFileName);

                if (!File.Exists(fullPath))
                    fullPath = Path.Combine(Application.StartupPath, cleanFileName);

                if (File.Exists(fullPath))
                {
                    using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        pbProductImage.Image = Image.FromStream(fs);
                    }
                    pbProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            catch { }
        }

        private void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text) || cmbProducts.SelectedValue == null)
            {
                MessageBox.Show("กรุณากรอกรีวิวและเลือกสินค้าด้วยครับ"); return;
            }

            if (db.OpenConnection())
            {
                MySqlTransaction tr = db.GetConnection().BeginTransaction();
                try
                {
                    // 1. บันทึกข้อมูลรีวิวลงฐานข้อมูล
                    string sqlReview = "INSERT INTO reviews (order_id, product_id, user_id, rating, comment, review_date) " +
                                       "VALUES (@oid, @pid, @uid, @rate, @msg, NOW())";
                    MySqlCommand cmd1 = new MySqlCommand(sqlReview, db.GetConnection(), tr);
                    cmd1.Parameters.AddWithValue("@oid", _orderId);
                    cmd1.Parameters.AddWithValue("@pid", cmbProducts.SelectedValue);
                    cmd1.Parameters.AddWithValue("@uid", GlobalVariables.CurrentUserID);
                    cmd1.Parameters.AddWithValue("@rate", cmbRating.SelectedItem.ToString());
                    cmd1.Parameters.AddWithValue("@msg", txtComment.Text.Trim());
                    cmd1.ExecuteNonQuery();

                    // 2. อัปเดตสถานะออเดอร์เป็น 'รีวิวแล้ว'
                    string sqlUpdate = "UPDATE orders SET status = 'รีวิวแล้ว' WHERE order_id = @oid";
                    MySqlCommand cmd2 = new MySqlCommand(sqlUpdate, db.GetConnection(), tr);
                    cmd2.Parameters.AddWithValue("@oid", _orderId);
                    cmd2.ExecuteNonQuery();

                    tr.Commit();
                    MessageBox.Show("รีวิวเรียบร้อย ขอบคุณครับ!");

                    // ⭐️ ส่งสัญญาณกลับไปหน้า Profile ว่าสำเร็จ
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show("ผิดพลาด: " + ex.Message);
                }
                finally
                {
                    // แก้ไข Error CS1061: ใช้ชื่อ Method ที่ถูกต้องใน ricedatabase
                    db.CloseConnection();
                }
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e) { this.Close(); }
    }
}