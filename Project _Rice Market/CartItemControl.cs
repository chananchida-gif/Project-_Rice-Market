using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // ต้องมี
using System.Windows.Forms;

namespace Project__Rice_Market
{
    // ⭐️ 1. Delegates สำหรับ Events ที่ CartItemControl จะส่งออกไป ⭐️
    // ต้องอยู่ภายใน namespace แต่ด้านนอกคลาส CartItemControl
    public delegate void ItemQuantityChangedEventHandler(object sender, int cartItemId, int newQuantity);
    public delegate void ItemRemovedEventHandler(object sender, int cartItemId);
    public delegate void ItemSelectionChangedEventHandler(object sender, int cartItemId, bool isSelected);

    public partial class CartItemControl : UserControl
    {
        // ⭐️ 2. Properties สำหรับเก็บข้อมูลสินค้าในตะกร้า ⭐️
        public int CartItemId { get; private set; }
        public int ProductId { get; private set; }

        // ⭐️ ต้องมี Label ชื่อ lblItemName ใน Designer ⭐️
        public string CartProductName
        {
            get => lblItemName.Text;
            private set => lblItemName.Text = value;
        }

        public decimal Price { get; private set; } // ราคาสินค้าต่อหน่วย (จากฐานข้อมูล)

        private int _quantity; // เพิ่ม private backing field
        // ⭐️ แก้ไข Quantity Property ให้ไม่เรียก Event ตอน Set ค่าภายใน ⭐️
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value) // เรียก Event ก็ต่อเมื่อค่าเปลี่ยน
                {
                    _quantity = value;
                    // ⭐️ ตรวจสอบว่า txtQuantity มีอยู่และไม่เป็น null ก่อนอัปเดต ⭐️
                    if (txtQuantity != null) txtQuantity.Text = _quantity.ToString();
                    // อัปเดตราคารวมของรายการนี้
                    if (lblTotalPricePerItem != null) lblTotalPricePerItem.Text = $"รวม: {Price * _quantity:N2} บาท";

                    // เรียก Event เฉพาะเมื่อจำนวนมีการเปลี่ยนแปลงจากผู้ใช้ (ผ่านปุ่ม +/-)
                    // หรือเมื่อมีการอัปเดตจากภายนอกและต้องการแจ้ง Page_Cart
                    ItemQuantityChanged?.Invoke(this, CartItemId, _quantity);
                }
            }
        }

        public bool IsSelected
        {
            get => cbSelectItem.Checked; // ⭐️ ต้องมี CheckBox ชื่อ cbSelectItem ใน Designer ⭐️
            set => cbSelectItem.Checked = value;
        }

        // ⭐️ 3. Events ที่ CartItemControl จะส่งออกไปให้ Form หลัก (Page_Cart) ⭐️
        public event ItemQuantityChangedEventHandler ItemQuantityChanged;
        public event ItemRemovedEventHandler ItemRemoved;
        public event ItemSelectionChangedEventHandler ItemSelectionChanged;

        public CartItemControl()
        {
            InitializeComponent();
            // ตรวจสอบว่า Controls ถูกสร้างแล้วก่อนตั้งค่า Text
            if (lblItemPrice != null) lblItemPrice.Text = "";
            if (lblTotalPricePerItem != null) lblTotalPricePerItem.Text = "";
            AttachEvents(); // ผูก Event Handlers ให้ Controls ภายใน
        }

        public CartItemControl(DataRow cartItemData) : this() // เรียก constructor ไม่มี parameter ก่อน
        {
            LoadCartItemData(cartItemData); // โหลดข้อมูลจาก DataRow
            // AttachEvents(); // ไม่ต้องเรียกซ้ำ เพราะ constructor ว่างๆ เรียกไปแล้ว
        }

        private void LoadCartItemData(DataRow row)
        {
            try
            {
                // ⭐️ ตรวจสอบว่าชื่อคอลัมน์ใน DataRow ตรงกับชื่อเหล่านี้ ⭐️
                CartItemId = Convert.ToInt32(row["cart_item_id"]);
                ProductId = Convert.ToInt32(row["product_id"]);
                CartProductName = row["product_name"].ToString(); // ตั้งค่า lblItemName ตรงนี้
                Price = Convert.ToDecimal(row["price"]);

                // ตั้งค่า Quantity โดยไม่เรียก Event ทันที
                _quantity = Convert.ToInt32(row["quantity"]);
                if (txtQuantity != null) txtQuantity.Text = _quantity.ToString();

                // ⭐️ แสดงราคาต่อหน่วยและราคารวมต่อรายการ ⭐️
                if (lblItemPrice != null) lblItemPrice.Text = $"{Price:N2} บาท"; // ⭐️ ต้องมี Label ชื่อ lblItemPrice ใน Designer ⭐️
                if (lblTotalPricePerItem != null) lblTotalPricePerItem.Text = $"รวม: {Price * _quantity:N2} บาท"; // ⭐️ (Optional) เพิ่ม Label แสดงราคารวมต่อรายการ ⭐️

                cbSelectItem.Checked = true; // ตั้งค่าเริ่มต้นให้ถูกเลือก

                // ⭐️⭐️⭐️ แก้ไขการโหลดรูปภาพ ⭐️⭐️⭐️
                string imagePath = row["image_path"].ToString();
                if (pbItemImage != null && !string.IsNullOrEmpty(imagePath))
                {
                    // คุณอาจจะเก็บแค่ชื่อไฟล์รูปภาพใน DB (เช่น "image1.jpg")
                    // หรือเก็บเป็น full path (เช่น "C:/path/to/image1.jpg")
                    // สมมติว่าใน DB เก็บแค่ชื่อไฟล์ และรูปภาพอยู่ในโฟลเดอร์ ProductImages ใน Debug folder
                    string fullPath = Path.Combine(Application.StartupPath, "ProductImages", imagePath);

                    // ตรวจสอบว่าไฟล์รูปภาพมีอยู่จริงหรือไม่
                    if (File.Exists(fullPath))
                    {
                        try
                        {
                            // สร้างสำเนาของรูปภาพเพื่อป้องกันการล็อกไฟล์
                            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                pbItemImage.Image = new Bitmap(Image.FromStream(stream));
                            }
                            pbItemImage.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        catch (Exception imgEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error loading image {fullPath}: {imgEx.Message}");
                            pbItemImage.Image = null; // หรือรูปภาพ default
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"File NOT FOUND at: {fullPath}");
                        pbItemImage.Image = null; // หรือรูปภาพ default
                    }
                }
                else if (pbItemImage != null)
                {
                    pbItemImage.Image = null; // หากไม่มี path รูป
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cart item data: " + ex.Message, "Cart Item Load Error");
            }
        }

        private void AttachEvents()
        {
            // ⭐️⭐️⭐️ แก้ไขตรงนี้: ตรวจสอบชื่อ Controls ใน Designer และผูก Event ให้ถูกต้อง ⭐️⭐️⭐️
            // จากรูป Design:
            // CheckBox = cbSelectItem
            // PictureBox = pbItemImage
            // Label "ชื่อ:" = lblItemName
            // Label "ราคา:" = lblItemPrice (เพิ่มเข้าไปใน Designer)
            // Label "รวม:" = lblTotalPricePerItem (เพิ่มเข้าไปใน Designer)
            // Button "-" = btnDecrease
            // TextBox จำนวน = txtQuantity
            // Button "+" = btnIncrease
            // PictureBox "x" (ลบ) = pbRemoveItem (หรือชื่ออื่นที่คุณตั้ง)

            if (btnIncrease != null) btnIncrease.Click += BtnIncrease_Click;
            if (btnDecrease != null) btnDecrease.Click += BtnDecrease_Click;
            if (btnRemove != null) btnRemove.Click += BtnRemove_Click; // ⭐️ ผูกกับ PictureBox ที่เป็นปุ่มลบ ⭐️
            if (cbSelectItem != null) cbSelectItem.CheckedChanged += CbSelectItem_CheckedChanged;

            // txtQuantity ควรเป็น ReadOnly และอัปเดตผ่านปุ่ม +/- เท่านั้น
            if (txtQuantity != null) txtQuantity.ReadOnly = true;
        }

        // Event Handler สำหรับการคลิกที่ UserControl ทั้งตัวหรือ Control ภายในที่ไม่ใช่ปุ่ม +/- / ลบ
        private void CartItemControl_Click(object sender, EventArgs e)
        {
            // สามารถเพิ่ม Logic การเลือกสินค้าเมื่อคลิกที่ Card หรือเปิดหน้า Product Detail ได้ที่นี่
            // ตัวอย่าง: cbSelectItem.Checked = !cbSelectItem.Checked; 
            // หรือ: Page_ProductDetail detailForm = new Page_ProductDetail(ProductId); detailForm.ShowDialog();
        }

        // ⭐️ Event Handlers สำหรับปุ่ม +/- และลบสินค้า ⭐️
        private void BtnIncrease_Click(object sender, EventArgs e)
        {
            // สามารถเพิ่ม Logic ตรวจสอบ Stock ได้ที่นี่ ถ้ามีข้อมูล stock_quantity ใน DataRow
            Quantity++; // เพิ่มผ่าน Quantity Property ที่แก้ไขแล้ว
        }

        private void BtnDecrease_Click(object sender, EventArgs e)
        {
            if (Quantity > 1) // ⭐️ แก้ไข: ลดจำนวนถ้ามากกว่า 1 ⭐️
            {
                Quantity--; // ลดผ่าน Quantity Property ที่แก้ไขแล้ว
            }
            else if (Quantity == 1) // ⭐️ ถ้าเหลือ 1 แล้วกดลดอีก ให้ถามว่าจะลบไหม ⭐️
            {
                // ถ้าคุณต้องการให้ถามทุกครั้งเมื่อเหลือ 1 ชิ้นแล้วกดลด
                if (MessageBox.Show("คุณต้องการลบสินค้ารายการนี้ออกจากตะกร้า?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ItemRemoved?.Invoke(this, CartItemId);
                    // ไม่ต้องลบตัวเองออกจาก Parent ตรงนี้ เพราะ Page_Cart จะเป็นคนโหลดรายการใหม่ทั้งหมด
                }
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            // Logic ยืนยันการลบจะอยู่ใน Page_Cart เพื่อให้สามารถจัดการ UI ได้ง่ายขึ้น
            // เราแค่ส่ง Event ไปบอก Page_Cart ว่ามีการร้องขอให้ลบรายการนี้
            ItemRemoved?.Invoke(this, CartItemId);
            // ไม่ต้องลบตัวเองออกจาก Parent ตรงนี้ เพราะ Page_Cart จะเป็นคนโหลดรายการใหม่ทั้งหมด
            // this.Parent?.Controls.Remove(this); // คอมเมนต์บรรทัดนี้ออก
        }

        private void CbSelectItem_CheckedChanged(object sender, EventArgs e)
        {
            ItemSelectionChanged?.Invoke(this, CartItemId, cbSelectItem.Checked);
        }

        // เมธอดอื่นๆ (ไม่ได้ใช้งาน)
        private void CartItemControl_Load(object sender, EventArgs e) { }
        private void pbItemImage_Click(object sender, EventArgs e) { }
    }
}