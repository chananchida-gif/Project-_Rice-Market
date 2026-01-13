using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_ShowQRCode : Form
    {
        private readonly int _orderId;
        private readonly decimal _amount;
        private readonly ricedatabase db = new ricedatabase();
        private Form currentChildForm = null;

        public Form_ShowQRCode(int orderId, decimal finalAmount)
        {
            InitializeComponent();
            this._orderId = orderId;
            this._amount = finalAmount;

            // ตั้งค่าหน้าจอ
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // แสดงยอดเงินทันทีที่สร้างฟอร์ม (ป้องกันยอดเป็น 0)
            if (lblAmountDue != null)
            {
                lblAmountDue.Text = $"ยอดที่ต้องโอน: {_amount:N2} บาท";
                lblAmountDue.ForeColor = Color.DarkRed;
            }
        }

        private void Form_ShowQRCode_Load(object sender, EventArgs e)
        {
            LoadQRCodeImage();
        }

        // --- แก้ไขไอคอนรูปบ้านให้กดกลับได้ ---
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close(); // ปิดหน้า QR เพื่อกลับไปหน้าหลัก
        }

        private void LoadQRCodeImage()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "Resources", "shop_qr.jpg");
                if (File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                        pbQRCode.Image = Image.FromStream(fs);
                    pbQRCode.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            catch { }
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog op = new OpenFileDialog())
            {
                op.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (op.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var s = new FileStream(op.FileName, FileMode.Open, FileAccess.Read))
                        {
                            picSlipPreview.Image = Image.FromStream(s);
                            picSlipPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        if (MessageBox.Show("ยืนยันการส่งสลิป?", "ยืนยัน", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            SaveSlipAndConfirm(op.FileName);
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
        }

        private void SaveSlipAndConfirm(string source)
        {
            try
            {
                string folder = Path.Combine(Application.StartupPath, "PaymentSlips");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                string fileName = $"slip_{_orderId}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(source)}";
                File.Copy(source, Path.Combine(folder, fileName), true);

                if (db.OpenConnection())
                {
                    string sql = "UPDATE orders SET status = 'รอตรวจสอบ', payment_proof_image = @img WHERE order_id = @oid";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@img", fileName);
                    cmd.Parameters.AddWithValue("@oid", _orderId);
                    cmd.ExecuteNonQuery();
                    db.CloseConnection();
                    MessageBox.Show("แจ้งชำระเงินแล้ว รอเจ้าหน้าที่ตรวจสอบครับ");
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void LoadInitialContent() { }
    }
}