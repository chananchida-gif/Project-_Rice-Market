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
    public partial class Admin_Dashboard : Form
    {
        // 1. ตัวแปรสำหรับเก็บชื่อผู้ใช้ที่ล็อกอินอยู่
        private string loggedInUserName;

        // 2. ตัวแปรสำหรับเก็บ Form ลูกที่กำลังแสดงอยู่ใน panelContent
        private Form activeChildForm = null;
        private bool isLoggingOut = false; // เพิ่มบรรทัดนี้
        public Admin_Dashboard() : this("Administrator (Designer)")
        {
            // โค้ดในส่วนนี้จะว่างเปล่า แต่จะเรียก Constructor ด้านล่าง
        }
        public Admin_Dashboard(string userName)
        {
            InitializeComponent(); // ต้องเป็นบรรทัดแรกเสมอ
            this.loggedInUserName = userName;
            InitializeDashboardSettings();    // ตั้งค่าเริ่มต้นของ Dashboard
        }
        private void InitializeDashboardSettings()
        {
            // ซ่อน Sub-menus ทั้งหมดเมื่อ Form โหลดครั้งแรก
            if (panelProductSubMenu != null) panelProductSubMenu.Visible = false;
            if (panelUsersSubMenu != null) panelUsersSubMenu.Visible = false;
            // TODO: เพิ่มการซ่อน Sub-menus อื่นๆ ที่คุณมี

            // อัปเดต Label แสดงชื่อผู้ใช้ที่ล็อกอินอยู่
            if (lblHeaderTitle != null)
            {
                lblHeaderTitle.Text = $"ผู้ดูแล: {loggedInUserName}";
            }

            // ตั้งค่าเริ่มต้นสำหรับ lblHeaderTitle 
            if (lblHeaderTitle != null)
            {
                lblHeaderTitle.Text = "ยินดีต้อนรับสู่ Admin Dashboard";
            }
        }
        private void HideAllSubMenus(Panel exceptionPanel = null)
        {
            if (panelProductSubMenu != null && panelProductSubMenu != exceptionPanel)
            {
                panelProductSubMenu.Visible = false;
            }
            if (panelUsersSubMenu != null && panelUsersSubMenu != exceptionPanel)
            {
                panelUsersSubMenu.Visible = false;
            }
            // TODO: เพิ่มการซ่อน Sub-menus อื่นๆ
        }
        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            HideAllSubMenus(panelProductSubMenu);

            if (panelProductSubMenu != null)
            {
                panelProductSubMenu.Visible = !panelProductSubMenu.Visible;
            }
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            HideAllSubMenus(panelUsersSubMenu);

            if (panelUsersSubMenu != null)
            {
                panelUsersSubMenu.Visible = !panelUsersSubMenu.Visible;
            }
        }
        public void LoadChildForm(Form childForm)
        {
            // 1. ปิดและ Dispose Form ลูกเก่า
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
            }
            activeChildForm = childForm;

            // 2. ตั้งค่า Form ลูก
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // 3. เคลียร์ Control เก่าและเพิ่ม Form ลูกใหม่
            if (panelContent != null)
            {
                panelContent.Controls.Clear();
                panelContent.Controls.Add(childForm);
                panelContent.Tag = childForm;
            }

            // 4. แสดง Form ลูก
            childForm.BringToFront();
            childForm.Show();

            // 5. อัปเดต Label หัวข้อ
            if (lblHeaderTitle != null)
            {
                lblHeaderTitle.Text = childForm.Text;
            }
        }
        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            LoadChildForm(new Form_AddProduct());
        }

        private void btnEditDeleteProduct_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            // ใช้งานโค้ดเดิมที่ถูกต้อง
            Form_ProductList productListForm = new Form_ProductList(loggedInUserName);
            LoadChildForm(productListForm);
        }

        private void btnSetPromotion_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            Form_SetPromotion promoForm = new Form_SetPromotion(this);
            LoadChildForm(promoForm);
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            LoadChildForm(new Form_OrderManagement());
        }

        private void btucustomer_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            LoadChildForm(new Form_CustomerManagement());
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            HideAllSubMenus();
            LoadChildForm(new Form_Reports());
        }

        /// <summary>
        /// ปุ่ม Profile ของ Admin: ส่ง Username ไปให้ Form Profile
        /// </summary>
        private void butProfile_Click(object sender, EventArgs e)
        {
            // 1. ล้างข้อมูลหรือคอนโทรลเดิมที่อยู่ใน panelContent ออกก่อน
            panelContent.Controls.Clear();

            // 2. สร้างออบเจกต์ของหน้า Form_AdminProfile
            // หมายเหตุ: ส่ง "admin" เข้าไปตามที่เราแก้ไข Constructor ไว้ก่อนหน้านี้
            Form_AdminProfile profileForm = new Form_AdminProfile("admin");

            // 3. ตั้งค่าคุณสมบัติเพื่อให้ Form แสดงผลภายใน Panel ได้
            profileForm.TopLevel = false;           // กำหนดไม่ให้เป็นหน้าต่างแยกอิสระ
            profileForm.FormBorderStyle = FormBorderStyle.None; // เอาขอบหน้าต่างออก
            profileForm.Dock = DockStyle.Fill;      // ให้แสดงผลเต็มพื้นที่ panelContent

            // 4. เพิ่มหน้า Form เข้าไปใน panelContent และสั่งให้แสดงผล
            panelContent.Controls.Add(profileForm);
            profileForm.Show();
        }
        private void butLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "คุณแน่ใจหรือไม่ว่าต้องการออกจากระบบ?",
                "ยืนยันการออกจากระบบ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true; // 1. บอกระบบว่านี่คือการ Logout นะ (ห้ามปิดโปรแกรมทั้งหมด)

                login_form1 loginForm = new login_form1();
                loginForm.Show();

                this.Close(); // 2. สั่งปิดหน้า Dashboard
            }
        }

        private void Admin_Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            // ถ้า "ไม่ใช่" การ Logout (เช่น กดปุ่ม X ปิดหน้าต่างเอง) ให้ปิดโปรแกรมทั้งหมด
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // แอดมินล็อกอินด้วยชื่อ admin
            Form_Chat chat = new Form_Chat("admin", "");
            chat.Show();
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            // แทนที่ MessageBox เดิมด้วยการเปิดฟอร์มโปรไฟล์
            // ส่งชื่อแอดมินเข้าไป (สมมติแอดมินชื่อ "admin")
            Form_AdminProfile profileForm = new Form_AdminProfile("admin");

            // แสดงแบบกึ่งกลางหน้าจอ Dashboard
            profileForm.StartPosition = FormStartPosition.CenterParent;
            profileForm.ShowDialog(); // ใช้ ShowDialog เพื่อให้เป็นหน้าต่างป๊อปอัพ
        }
    }
}