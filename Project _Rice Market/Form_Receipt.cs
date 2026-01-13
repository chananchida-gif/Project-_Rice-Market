using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text; // ต้องมี iTextSharp
using iTextSharp.text.pdf;

namespace Project__Rice_Market
{
    public partial class Form_Receipt : Form
    {
        Color myCreamColor = Color.FromArgb(245, 235, 210);

        public Form_Receipt(string orderId, string customer, string date, DataTable items, string total)
        {
            InitializeComponent();

            // --- ตั้งค่าหน้าตาฟอร์ม ---
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = myCreamColor;
            this.StartPosition = FormStartPosition.CenterParent;

            // --- ใส่ข้อมูลหัวกระดาษ ---
            lblOrderId.Text = "เลขที่ออเดอร์ : " + orderId;
            lblCustomer.Text = "ลูกค้า : " + customer;

            string cleanDate = date.Replace("วันที่ :", "").Replace("วันที่สั่ง :", "").Trim();
            lblDate.Text = "วันที่ : " + cleanDate;


            // --- คำนวณเงินถอย VAT 7% ---
            decimal gTotal = 0;
            if (decimal.TryParse(total.Replace(",", ""), out gTotal))
            {
                decimal sub = gTotal / 1.07m;
                decimal vat = gTotal - sub;

                lblSubTotal.Text = "Sub Total : " + sub.ToString("N2");
                lblTax.Text = "Vat 7%    : " + vat.ToString("N2");
                lblDiscount.Text = "ส่วนลด    : 0.00";
                lblGrandTotal.Text = "รวมทั้งหมด : " + gTotal.ToString("N2");
            }

           

            SetupReceiptGrid();
            PopulateItems(items);
        }

        private void SetupReceiptGrid()
        {
            dgvReceiptItems.AutoGenerateColumns = false;
            dgvReceiptItems.Rows.Clear();
            dgvReceiptItems.BackgroundColor = myCreamColor;
            dgvReceiptItems.BorderStyle = BorderStyle.None;
            dgvReceiptItems.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvReceiptItems.RowHeadersVisible = false;
            dgvReceiptItems.EnableHeadersVisualStyles = false;

            // ล้างสีน้ำเงินตอนเลือก
            dgvReceiptItems.DefaultCellStyle.BackColor = myCreamColor;
            dgvReceiptItems.DefaultCellStyle.SelectionBackColor = myCreamColor;
            dgvReceiptItems.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvReceiptItems.ColumnHeadersDefaultCellStyle.BackColor = myCreamColor;
        }

        private void PopulateItems(DataTable items)
        {
            if (items == null) return;
            int no = 1;
            foreach (DataRow row in items.Rows)
                dgvReceiptItems.Rows.Add(no++, row[0], Convert.ToDecimal(row[1]).ToString("N2"), row[2]);
        }

        // ⭐️ ฟังก์ชันสำหรับสร้างไฟล์ PDF ⭐️
        public void ExportToPDF()
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF File|*.pdf", FileName = "Receipt_" + DateTime.Now.ToString("yyyyMMdd_HHmm") };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. ถ่ายภาพหน้าฟอร์ม
                    Bitmap bmp = new Bitmap(this.Width, this.Height);
                    this.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, this.Width, this.Height));

                    // 2. สร้าง PDF ด้วย iTextSharp
                    iTextSharp.text.Rectangle pageSize = new iTextSharp.text.Rectangle(this.Width, this.Height);
                    Document doc = new Document(pageSize, 0, 0, 0, 0);
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();

                    iTextSharp.text.Image pdfImg = iTextSharp.text.Image.GetInstance(bmp, ImageFormat.Png);
                    doc.Add(pdfImg);
                    doc.Close();

                    MessageBox.Show("พิมพ์ใบเสร็จเป็น PDF สำเร็จ!", "สำเร็จ");
                    System.Diagnostics.Process.Start(sfd.FileName); // เปิดไฟล์ดูทันที
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show("Error PDF: " + ex.Message); }
            }
        }

        private System.Drawing.Image SetOpacity(System.Drawing.Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix matrix = new ColorMatrix { Matrix33 = opacity };
                ImageAttributes attr = new ImageAttributes();
                attr.SetColorMatrix(matrix);
                g.DrawImage(image, new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attr);
            }
            return bmp;
        }
    }
}