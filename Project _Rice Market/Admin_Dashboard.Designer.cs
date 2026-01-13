namespace Project__Rice_Market
{
    partial class Admin_Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin_Dashboard));
            this.btnMenu = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelUsersSubMenu = new System.Windows.Forms.Panel();
            this.btucustomer = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnManageOrders = new System.Windows.Forms.Button();
            this.panelProductSubMenu = new System.Windows.Forms.Panel();
            this.btnSetPromotion = new System.Windows.Forms.Button();
            this.btnEditDeleteProduct = new System.Windows.Forms.Button();
            this.btnAddNewProduct = new System.Windows.Forms.Button();
            this.btnManageProducts = new System.Windows.Forms.Button();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.butLogout = new System.Windows.Forms.Button();
            this.butProfile = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            this.panelUsersSubMenu.SuspendLayout();
            this.panelProductSubMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnMenu.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.Location = new System.Drawing.Point(124, 16);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(50, 42);
            this.btnMenu.TabIndex = 16;
            this.btnMenu.Text = "☰";
            this.btnMenu.UseVisualStyleBackColor = false;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.panelMenu.Controls.Add(this.panelUsersSubMenu);
            this.panelMenu.Controls.Add(this.btnReport);
            this.panelMenu.Controls.Add(this.btnManageUsers);
            this.panelMenu.Controls.Add(this.btnManageOrders);
            this.panelMenu.Controls.Add(this.panelProductSubMenu);
            this.panelMenu.Controls.Add(this.btnManageProducts);
            this.panelMenu.Controls.Add(this.btnMenu);
            this.panelMenu.Controls.Add(this.pictureBox10);
            this.panelMenu.Controls.Add(this.pictureBox9);
            this.panelMenu.Controls.Add(this.pictureBox7);
            this.panelMenu.Controls.Add(this.butLogout);
            this.panelMenu.Controls.Add(this.butProfile);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 1144);
            this.panelMenu.TabIndex = 22;
            // 
            // panelUsersSubMenu
            // 
            this.panelUsersSubMenu.Controls.Add(this.btucustomer);
            this.panelUsersSubMenu.Location = new System.Drawing.Point(33, 751);
            this.panelUsersSubMenu.Name = "panelUsersSubMenu";
            this.panelUsersSubMenu.Size = new System.Drawing.Size(136, 65);
            this.panelUsersSubMenu.TabIndex = 0;
            // 
            // btucustomer
            // 
            this.btucustomer.Location = new System.Drawing.Point(18, 12);
            this.btucustomer.Name = "btucustomer";
            this.btucustomer.Size = new System.Drawing.Size(99, 43);
            this.btucustomer.TabIndex = 7;
            this.btucustomer.Text = "ลูกค้า";
            this.btucustomer.UseVisualStyleBackColor = true;
            this.btucustomer.Click += new System.EventHandler(this.btucustomer_Click);
            // 
            // btnReport
            // 
            this.btnReport.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReport.Location = new System.Drawing.Point(38, 831);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(131, 51);
            this.btnReport.TabIndex = 27;
            this.btnReport.Text = "report";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageUsers.Location = new System.Drawing.Point(37, 697);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(127, 48);
            this.btnManageUsers.TabIndex = 26;
            this.btnManageUsers.Text = "จัดการ";
            this.btnManageUsers.UseVisualStyleBackColor = true;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            // 
            // btnManageOrders
            // 
            this.btnManageOrders.Font = new System.Drawing.Font("Microsoft YaHei", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageOrders.Location = new System.Drawing.Point(36, 631);
            this.btnManageOrders.Name = "btnManageOrders";
            this.btnManageOrders.Size = new System.Drawing.Size(131, 48);
            this.btnManageOrders.TabIndex = 24;
            this.btnManageOrders.Text = "คำสั่งซื้อทั้งหมด";
            this.btnManageOrders.UseVisualStyleBackColor = true;
            this.btnManageOrders.Click += new System.EventHandler(this.btnManageOrders_Click);
            // 
            // panelProductSubMenu
            // 
            this.panelProductSubMenu.Controls.Add(this.btnSetPromotion);
            this.panelProductSubMenu.Controls.Add(this.btnEditDeleteProduct);
            this.panelProductSubMenu.Controls.Add(this.btnAddNewProduct);
            this.panelProductSubMenu.Location = new System.Drawing.Point(20, 413);
            this.panelProductSubMenu.Name = "panelProductSubMenu";
            this.panelProductSubMenu.Size = new System.Drawing.Size(154, 197);
            this.panelProductSubMenu.TabIndex = 23;
            this.panelProductSubMenu.Visible = false;
            // 
            // btnSetPromotion
            // 
            this.btnSetPromotion.Location = new System.Drawing.Point(12, 138);
            this.btnSetPromotion.Name = "btnSetPromotion";
            this.btnSetPromotion.Size = new System.Drawing.Size(128, 45);
            this.btnSetPromotion.TabIndex = 2;
            this.btnSetPromotion.Text = "โปรโมชั่น";
            this.btnSetPromotion.UseVisualStyleBackColor = true;
            this.btnSetPromotion.Click += new System.EventHandler(this.btnSetPromotion_Click);
            // 
            // btnEditDeleteProduct
            // 
            this.btnEditDeleteProduct.Location = new System.Drawing.Point(12, 74);
            this.btnEditDeleteProduct.Name = "btnEditDeleteProduct";
            this.btnEditDeleteProduct.Size = new System.Drawing.Size(127, 51);
            this.btnEditDeleteProduct.TabIndex = 1;
            this.btnEditDeleteProduct.Text = "แก้ไข / ลบสินค้า";
            this.btnEditDeleteProduct.UseVisualStyleBackColor = true;
            this.btnEditDeleteProduct.Click += new System.EventHandler(this.btnEditDeleteProduct_Click);
            // 
            // btnAddNewProduct
            // 
            this.btnAddNewProduct.Location = new System.Drawing.Point(13, 15);
            this.btnAddNewProduct.Name = "btnAddNewProduct";
            this.btnAddNewProduct.Size = new System.Drawing.Size(127, 48);
            this.btnAddNewProduct.TabIndex = 0;
            this.btnAddNewProduct.Text = "เพิ่มสินค้า";
            this.btnAddNewProduct.UseVisualStyleBackColor = true;
            this.btnAddNewProduct.Click += new System.EventHandler(this.btnAddNewProduct_Click);
            // 
            // btnManageProducts
            // 
            this.btnManageProducts.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageProducts.Location = new System.Drawing.Point(35, 362);
            this.btnManageProducts.Name = "btnManageProducts";
            this.btnManageProducts.Size = new System.Drawing.Size(129, 45);
            this.btnManageProducts.TabIndex = 22;
            this.btnManageProducts.Text = "จัดการสินค้า";
            this.btnManageProducts.UseVisualStyleBackColor = true;
            this.btnManageProducts.Click += new System.EventHandler(this.btnManageProducts_Click);
            // 
            // pictureBox10
            // 
            this.pictureBox10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.pictureBox10.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox10.Image")));
            this.pictureBox10.Location = new System.Drawing.Point(12, 127);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(172, 173);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox10.TabIndex = 15;
            this.pictureBox10.TabStop = false;
            this.pictureBox10.Click += new System.EventHandler(this.pictureBox10_Click);
            // 
            // pictureBox9
            // 
            this.pictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox9.Image")));
            this.pictureBox9.Location = new System.Drawing.Point(25, 1055);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(30, 36);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox9.TabIndex = 15;
            this.pictureBox9.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(25, 997);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(28, 39);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 15;
            this.pictureBox7.TabStop = false;
            // 
            // butLogout
            // 
            this.butLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.butLogout.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butLogout.Location = new System.Drawing.Point(60, 1049);
            this.butLogout.Name = "butLogout";
            this.butLogout.Size = new System.Drawing.Size(114, 48);
            this.butLogout.TabIndex = 6;
            this.butLogout.Text = "Logout";
            this.butLogout.UseVisualStyleBackColor = false;
            this.butLogout.Click += new System.EventHandler(this.butLogout_Click);
            // 
            // butProfile
            // 
            this.butProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.butProfile.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butProfile.Location = new System.Drawing.Point(61, 990);
            this.butProfile.Name = "butProfile";
            this.butProfile.Size = new System.Drawing.Size(113, 53);
            this.butProfile.TabIndex = 4;
            this.butProfile.Text = "Profile";
            this.butProfile.UseVisualStyleBackColor = false;
            this.butProfile.Click += new System.EventHandler(this.butProfile_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(200, 91);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1698, 1053);
            this.panelContent.TabIndex = 23;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblHeaderTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(200, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1698, 91);
            this.panel1.TabIndex = 26;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1590, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(62, 69);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 27;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.lblHeaderTitle.Font = new System.Drawing.Font("Maiandra GD", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(30, 30);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(150, 39);
            this.lblHeaderTitle.TabIndex = 26;
            this.lblHeaderTitle.Text = "ยินดีต้อนรับ :";
            // 
            // Admin_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.ClientSize = new System.Drawing.Size(1898, 1144);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Admin_Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin_Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Admin_Dashboard_FormClosed);
            this.panelMenu.ResumeLayout(false);
            this.panelUsersSubMenu.ResumeLayout(false);
            this.panelProductSubMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Button butLogout;
        private System.Windows.Forms.Button butProfile;
        private System.Windows.Forms.Button btnManageProducts;
        private System.Windows.Forms.Panel panelProductSubMenu;
        private System.Windows.Forms.Button btnAddNewProduct;
        private System.Windows.Forms.Button btnEditDeleteProduct;
        private System.Windows.Forms.Button btnSetPromotion;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnManageOrders;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Panel panelUsersSubMenu;
        private System.Windows.Forms.Button btucustomer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}