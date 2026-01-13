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
        
        private string loggedInUserName;

        
        private Form activeChildForm = null;
        private bool isLoggingOut = false; 
        public Admin_Dashboard() : this("Administrator (Designer)")
        {
           
        }
        public Admin_Dashboard(string userName)
        {
            InitializeComponent(); 
            this.loggedInUserName = userName;
            InitializeDashboardSettings();    
        }
        private void InitializeDashboardSettings()
        {
            
            if (panelProductSubMenu != null) panelProductSubMenu.Visible = false;
            if (panelUsersSubMenu != null) panelUsersSubMenu.Visible = false;
//

            
            if (lblHeaderTitle != null)
            {
                lblHeaderTitle.Text = $"ผู้ดูแล: {loggedInUserName}";
            }

            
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
           
            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
            }
            activeChildForm = childForm;

            
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

           
            if (panelContent != null)
            {
                panelContent.Controls.Clear();
                panelContent.Controls.Add(childForm);
                panelContent.Tag = childForm;
            }

            
            childForm.BringToFront();
            childForm.Show();

            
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

        
        private void butProfile_Click(object sender, EventArgs e)
        {
            
            panelContent.Controls.Clear();

           
            Form_AdminProfile profileForm = new Form_AdminProfile("admin");

           
            profileForm.TopLevel = false;           
            profileForm.FormBorderStyle = FormBorderStyle.None; 
            profileForm.Dock = DockStyle.Fill;      

            //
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
                isLoggingOut = true; 

                login_form1 loginForm = new login_form1();
                loginForm.Show();

                this.Close(); 
            }
        }

        private void Admin_Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            Form_Chat chat = new Form_Chat("admin", "");
            chat.Show();
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            
            Form_AdminProfile profileForm = new Form_AdminProfile("admin");

           
            profileForm.StartPosition = FormStartPosition.CenterParent;
            profileForm.ShowDialog(); 
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }
    }
}