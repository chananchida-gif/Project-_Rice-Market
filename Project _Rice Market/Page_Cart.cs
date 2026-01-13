using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Page_Cart : Form
    {
        private ricedatabase db = new ricedatabase();
        public Page_Cart()
        {
            InitializeComponent();
            this.Load += Page_Cart_Load;
            cbSelectAll.CheckedChanged += CbSelectAll_CheckedChanged;
            txtSearchCart.TextChanged += TxtSearchCart_TextChanged;

            txtBuyAmount.ReadOnly = true;

            // ⭐️ ตั้งค่าปุ่ม "เลือกทั้งหมด" ให้เป็นว่างเปล่าตั้งแต่เริ่ม
            cbSelectAll.Checked = false;
        }

        private void Page_Cart_Load(object sender, EventArgs e)
        {
            LoadCartItems();
        }

        private void TxtSearchCart_TextChanged(object sender, EventArgs e)
        {
            LoadCartItems(txtSearchCart.Text.Trim());
        }

        private void LoadCartItems(string searchTerm = null)
        {
            flowLayoutPanelCartItems.Controls.Clear();

            if (GlobalVariables.CurrentUserID == 0)
            {
                ShowEmptyCartMessage("กรุณาเข้าสู่ระบบเพื่อดูสินค้าในตะกร้าของคุณ");
                UpdateCartSummary();
                return;
            }

            DataTable dtCartItems = db.LoadCartItemsFromDb(GlobalVariables.CurrentUserID, searchTerm);

            if (dtCartItems.Rows.Count == 0)
            {
                ShowEmptyCartMessage("ไม่พบสินค้าในตะกร้าของคุณ");
                UpdateCartSummary();
                return;
            }

            foreach (DataRow row in dtCartItems.Rows)
            {
                CartItemControl cartItem = new CartItemControl(row);

                // ⭐️⭐️ แก้ไขจุดนี้: สั่งให้ไม่เลือกสินค้าตั้งแต่ตอนโหลด ⭐️⭐️
                cartItem.IsSelected = false;

                cartItem.ItemQuantityChanged += CartItem_ItemQuantityChanged;
                cartItem.ItemSelectionChanged += CartItem_ItemSelectionChanged;
                cartItem.ItemRemoved += CartItem_ItemRemoved;
                flowLayoutPanelCartItems.Controls.Add(cartItem);
            }

            // รีเซ็ตสถานะปุ่มเลือกทั้งหมดให้เป็น false
            cbSelectAll.Checked = false;

            UpdateCartSummary(); // อัปเดตยอดรวม (จะเป็น 0)
        }

        private void ShowEmptyCartMessage(string message)
        {
            flowLayoutPanelCartItems.Controls.Clear();
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(10, 10);
            lblMessage.Font = new Font("Arial", 12, FontStyle.Italic);
            flowLayoutPanelCartItems.Controls.Add(lblMessage);
        }

        private void UpdateCartSummary()
        {
            int totalItems = 0;
            decimal totalPrice = 0;

            foreach (Control control in flowLayoutPanelCartItems.Controls)
            {
                if (control is CartItemControl cartItem && cartItem.IsSelected)
                {
                    totalItems += cartItem.Quantity;
                    totalPrice += cartItem.Price * cartItem.Quantity;
                }
            }
            txtBuyAmount.Text = totalItems.ToString("N0");
            lblTotalPrice.Text = totalPrice.ToString("N2");
        }

        private void CbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            bool selectAll = cbSelectAll.Checked;
            foreach (Control control in flowLayoutPanelCartItems.Controls)
            {
                if (control is CartItemControl cartItem)
                {
                    cartItem.IsSelected = selectAll;
                }
            }
            UpdateCartSummary();
        }

        private void CartItem_ItemQuantityChanged(object sender, int cartItemId, int newQuantity)
        {
            if (db.UpdateCartItemQuantity(cartItemId, newQuantity))
            {
                UpdateCartSummary();
            }
            else
            {
                MessageBox.Show("ไม่สามารถอัปเดตจำนวนสินค้าได้ โปรดลองอีกครั้ง", "เกิดข้อผิดพลาด");
                LoadCartItems(txtSearchCart.Text.Trim());
            }
        }

        private void CartItem_ItemSelectionChanged(object sender, int cartItemId, bool isSelected)
        {
            UpdateCartSummary();
            bool allSelected = true;

            if (flowLayoutPanelCartItems.Controls.Count == 0)
            {
                allSelected = false;
            }
            else
            {
                foreach (Control control in flowLayoutPanelCartItems.Controls)
                {
                    if (control is CartItemControl cartItem && !cartItem.IsSelected)
                    {
                        allSelected = false;
                        break;
                    }
                }
            }

            if (cbSelectAll.Checked != allSelected)
            {
                cbSelectAll.Checked = allSelected;
            }
        }

        private void CartItem_ItemRemoved(object sender, int cartItemId)
        {
            if (MessageBox.Show("คุณต้องการลบสินค้ารายการนี้ออกจากตะกร้าของคุณหรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (db.RemoveCartItem(cartItemId))
                {
                    MessageBox.Show("ลบสินค้าออกจากตะกร้าเรียบร้อยแล้ว", "สำเร็จ");
                    LoadCartItems(txtSearchCart.Text.Trim());
                }
                else
                {
                    MessageBox.Show("ไม่สามารถลบสินค้าได้ โปรดลองอีกครั้ง", "เกิดข้อผิดพลาด");
                }
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (GlobalVariables.CurrentUserID == 0)
            {
                MessageBox.Show("กรุณาเข้าสู่ระบบก่อนดำเนินการสั่งซื้อ", "ข้อผิดพลาด");
                return;
            }

            List<CheckoutItem> itemsToOrder = GetCheckedCartItems();
            if (itemsToOrder.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการสั่งซื้อ", "ไม่มีสินค้าถูกเลือก", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            decimal.TryParse(lblTotalPrice.Text, out total);

            // ⭐️ 1. รวบรวม ID เฉพาะรายการที่ลูกค้าติ๊กเลือก
            List<int> selectedIds = new List<int>();
            foreach (Control ctrl in flowLayoutPanelCartItems.Controls)
            {
                if (ctrl is CartItemControl item && item.IsSelected)
                {
                    selectedIds.Add(item.CartItemId);
                }
            }

            if (total > 0)
            {
                Page1_form mainForm = Application.OpenForms.OfType<Page1_form>().FirstOrDefault();
                if (mainForm != null)
                {
                    // ⭐️ 2. ส่งทั้งยอดเงิน และรายการ ID ที่เลือกไป
                    Page_Checkout checkoutPage = new Page_Checkout(total, selectedIds);
                    mainForm.SwitchToForm(checkoutPage);
                }
            }
        }

        private List<CheckoutItem> GetCheckedCartItems()
        {
            List<CheckoutItem> checkedItems = new List<CheckoutItem>();
            foreach (Control control in flowLayoutPanelCartItems.Controls)
            {
                if (control is CartItemControl cartItem && cartItem.IsSelected)
                {
                    checkedItems.Add(new CheckoutItem
                    {
                        CartItemId = cartItem.CartItemId,
                        ProductId = cartItem.ProductId,
                        ProductName = cartItem.CartProductName,
                        Quantity = cartItem.Quantity,
                    });
                }
            }
            return checkedItems;
        }
    }
}