namespace Project__Rice_Market
{
    partial class Form_CustomerManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_CustomerManagement));
            this.panelTop = new System.Windows.Forms.Panel();
            this.Panelcustomer = new System.Windows.Forms.Panel();
            this.dgvCustomerList = new System.Windows.Forms.DataGridView();
            this.ColCustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTotalOrders = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.txtSearchCustomer = new Project__Rice_Market.RoundedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Panelcustomerinformation = new System.Windows.Forms.Panel();
            this.txtCustomerEmail = new Project__Rice_Market.RoundedTextBox();
            this.txtCustomerAddress = new Project__Rice_Market.RoundedTextBox();
            this.txtCustomerPhone = new Project__Rice_Market.RoundedTextBox();
            this.txtCustomerName = new Project__Rice_Market.RoundedTextBox();
            this.dgvCustomerOrders = new System.Windows.Forms.DataGridView();
            this.ColOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOrderTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOrderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDetailAddress = new System.Windows.Forms.Label();
            this.lblDetailEmail = new System.Windows.Forms.Label();
            this.lblDetailPhone = new System.Windows.Forms.Label();
            this.lblDetailCustomerName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.Panelcustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.Panelcustomerinformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.panelTop.Location = new System.Drawing.Point(758, 30);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(59, 1021);
            this.panelTop.TabIndex = 0;
            // 
            // Panelcustomer
            // 
            this.Panelcustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.Panelcustomer.Controls.Add(this.dgvCustomerList);
            this.Panelcustomer.Controls.Add(this.pictureBox6);
            this.Panelcustomer.Controls.Add(this.txtSearchCustomer);
            this.Panelcustomer.Controls.Add(this.label1);
            this.Panelcustomer.Location = new System.Drawing.Point(18, 43);
            this.Panelcustomer.Name = "Panelcustomer";
            this.Panelcustomer.Size = new System.Drawing.Size(722, 998);
            this.Panelcustomer.TabIndex = 1;
            // 
            // dgvCustomerList
            // 
            this.dgvCustomerList.AllowUserToAddRows = false;
            this.dgvCustomerList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvCustomerList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomerList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColCustomerID,
            this.ColCustomerName,
            this.ColPhone,
            this.ColEmail,
            this.ColTotalOrders});
            this.dgvCustomerList.Location = new System.Drawing.Point(27, 115);
            this.dgvCustomerList.Name = "dgvCustomerList";
            this.dgvCustomerList.RowHeadersVisible = false;
            this.dgvCustomerList.RowHeadersWidth = 62;
            this.dgvCustomerList.RowTemplate.Height = 28;
            this.dgvCustomerList.Size = new System.Drawing.Size(667, 855);
            this.dgvCustomerList.TabIndex = 30;
            // 
            // ColCustomerID
            // 
            this.ColCustomerID.HeaderText = "ID";
            this.ColCustomerID.MinimumWidth = 8;
            this.ColCustomerID.Name = "ColCustomerID";
            this.ColCustomerID.Width = 60;
            // 
            // ColCustomerName
            // 
            this.ColCustomerName.HeaderText = "ชื่อลูกค้า";
            this.ColCustomerName.MinimumWidth = 8;
            this.ColCustomerName.Name = "ColCustomerName";
            this.ColCustomerName.Width = 200;
            // 
            // ColPhone
            // 
            this.ColPhone.HeaderText = "เบอร์โทร";
            this.ColPhone.MinimumWidth = 8;
            this.ColPhone.Name = "ColPhone";
            this.ColPhone.Width = 150;
            // 
            // ColEmail
            // 
            this.ColEmail.HeaderText = "อีเมล";
            this.ColEmail.MinimumWidth = 8;
            this.ColEmail.Name = "ColEmail";
            this.ColEmail.Width = 180;
            // 
            // ColTotalOrders
            // 
            this.ColTotalOrders.HeaderText = "จำนวนออเดอร์";
            this.ColTotalOrders.MinimumWidth = 8;
            this.ColTotalOrders.Name = "ColTotalOrders";
            this.ColTotalOrders.Width = 90;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.White;
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(412, 63);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(26, 36);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 29;
            this.pictureBox6.TabStop = false;
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.BorderColor = System.Drawing.Color.LightGray;
            this.txtSearchCustomer.BorderRadius = 10;
            this.txtSearchCustomer.BorderSize = 1;
            this.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchCustomer.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCustomer.Location = new System.Drawing.Point(27, 60);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(426, 41);
            this.txtSearchCustomer.TabIndex = 1;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "ลูกค้า";
            // 
            // Panelcustomerinformation
            // 
            this.Panelcustomerinformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.Panelcustomerinformation.Controls.Add(this.txtCustomerEmail);
            this.Panelcustomerinformation.Controls.Add(this.txtCustomerAddress);
            this.Panelcustomerinformation.Controls.Add(this.txtCustomerPhone);
            this.Panelcustomerinformation.Controls.Add(this.txtCustomerName);
            this.Panelcustomerinformation.Controls.Add(this.dgvCustomerOrders);
            this.Panelcustomerinformation.Controls.Add(this.label3);
            this.Panelcustomerinformation.Controls.Add(this.lblDetailAddress);
            this.Panelcustomerinformation.Controls.Add(this.lblDetailEmail);
            this.Panelcustomerinformation.Controls.Add(this.lblDetailPhone);
            this.Panelcustomerinformation.Controls.Add(this.lblDetailCustomerName);
            this.Panelcustomerinformation.Controls.Add(this.label2);
            this.Panelcustomerinformation.Location = new System.Drawing.Point(836, 43);
            this.Panelcustomerinformation.Name = "Panelcustomerinformation";
            this.Panelcustomerinformation.Size = new System.Drawing.Size(839, 998);
            this.Panelcustomerinformation.TabIndex = 2;
            // 
            // txtCustomerEmail
            // 
            this.txtCustomerEmail.BorderColor = System.Drawing.Color.LightGray;
            this.txtCustomerEmail.BorderRadius = 10;
            this.txtCustomerEmail.BorderSize = 1;
            this.txtCustomerEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerEmail.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerEmail.Location = new System.Drawing.Point(521, 139);
            this.txtCustomerEmail.Name = "txtCustomerEmail";
            this.txtCustomerEmail.Size = new System.Drawing.Size(297, 36);
            this.txtCustomerEmail.TabIndex = 34;
            // 
            // txtCustomerAddress
            // 
            this.txtCustomerAddress.BorderColor = System.Drawing.Color.LightGray;
            this.txtCustomerAddress.BorderRadius = 10;
            this.txtCustomerAddress.BorderSize = 1;
            this.txtCustomerAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerAddress.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerAddress.Location = new System.Drawing.Point(521, 78);
            this.txtCustomerAddress.Name = "txtCustomerAddress";
            this.txtCustomerAddress.Size = new System.Drawing.Size(297, 36);
            this.txtCustomerAddress.TabIndex = 33;
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.BorderColor = System.Drawing.Color.LightGray;
            this.txtCustomerPhone.BorderRadius = 10;
            this.txtCustomerPhone.BorderSize = 1;
            this.txtCustomerPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerPhone.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerPhone.Location = new System.Drawing.Point(153, 139);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(261, 36);
            this.txtCustomerPhone.TabIndex = 32;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BorderColor = System.Drawing.Color.LightGray;
            this.txtCustomerName.BorderRadius = 10;
            this.txtCustomerName.BorderSize = 1;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerName.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.Location = new System.Drawing.Point(109, 83);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(297, 36);
            this.txtCustomerName.TabIndex = 31;
            // 
            // dgvCustomerOrders
            // 
            this.dgvCustomerOrders.AllowUserToAddRows = false;
            this.dgvCustomerOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvCustomerOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColOrderID,
            this.ColOrderDate,
            this.ColOrderTotal,
            this.ColOrderStatus});
            this.dgvCustomerOrders.Location = new System.Drawing.Point(40, 241);
            this.dgvCustomerOrders.Name = "dgvCustomerOrders";
            this.dgvCustomerOrders.RowHeadersVisible = false;
            this.dgvCustomerOrders.RowHeadersWidth = 62;
            this.dgvCustomerOrders.RowTemplate.Height = 28;
            this.dgvCustomerOrders.Size = new System.Drawing.Size(757, 729);
            this.dgvCustomerOrders.TabIndex = 8;
            this.dgvCustomerOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomerOrders_CellContentClick);
            // 
            // ColOrderID
            // 
            this.ColOrderID.DataPropertyName = "order_id";
            this.ColOrderID.HeaderText = "ID";
            this.ColOrderID.MinimumWidth = 8;
            this.ColOrderID.Name = "ColOrderID";
            this.ColOrderID.Width = 80;
            // 
            // ColOrderDate
            // 
            this.ColOrderDate.DataPropertyName = "order_date";
            this.ColOrderDate.HeaderText = "วันที่";
            this.ColOrderDate.MinimumWidth = 8;
            this.ColOrderDate.Name = "ColOrderDate";
            this.ColOrderDate.Width = 350;
            // 
            // ColOrderTotal
            // 
            this.ColOrderTotal.DataPropertyName = "total_amount";
            this.ColOrderTotal.HeaderText = "ยอดรวม";
            this.ColOrderTotal.MinimumWidth = 8;
            this.ColOrderTotal.Name = "ColOrderTotal";
            this.ColOrderTotal.Width = 250;
            // 
            // ColOrderStatus
            // 
            this.ColOrderStatus.DataPropertyName = "status";
            this.ColOrderStatus.HeaderText = "สถานะ";
            this.ColOrderStatus.MinimumWidth = 8;
            this.ColOrderStatus.Name = "ColOrderStatus";
            this.ColOrderStatus.Width = 120;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(212, 42);
            this.label3.TabIndex = 7;
            this.label3.Text = "ประวัติการสั่งซื้อ";
            // 
            // lblDetailAddress
            // 
            this.lblDetailAddress.AutoSize = true;
            this.lblDetailAddress.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailAddress.Location = new System.Drawing.Point(449, 82);
            this.lblDetailAddress.Name = "lblDetailAddress";
            this.lblDetailAddress.Size = new System.Drawing.Size(59, 31);
            this.lblDetailAddress.TabIndex = 6;
            this.lblDetailAddress.Text = "ที่อยู่ : ";
            // 
            // lblDetailEmail
            // 
            this.lblDetailEmail.AutoSize = true;
            this.lblDetailEmail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailEmail.Location = new System.Drawing.Point(449, 138);
            this.lblDetailEmail.Name = "lblDetailEmail";
            this.lblDetailEmail.Size = new System.Drawing.Size(59, 31);
            this.lblDetailEmail.TabIndex = 5;
            this.lblDetailEmail.Text = "อีเมล :";
            // 
            // lblDetailPhone
            // 
            this.lblDetailPhone.AutoSize = true;
            this.lblDetailPhone.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailPhone.Location = new System.Drawing.Point(49, 138);
            this.lblDetailPhone.Name = "lblDetailPhone";
            this.lblDetailPhone.Size = new System.Drawing.Size(84, 31);
            this.lblDetailPhone.TabIndex = 4;
            this.lblDetailPhone.Text = "เบอร์โทร :";
            // 
            // lblDetailCustomerName
            // 
            this.lblDetailCustomerName.AutoSize = true;
            this.lblDetailCustomerName.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailCustomerName.Location = new System.Drawing.Point(49, 83);
            this.lblDetailCustomerName.Name = "lblDetailCustomerName";
            this.lblDetailCustomerName.Size = new System.Drawing.Size(44, 31);
            this.lblDetailCustomerName.TabIndex = 3;
            this.lblDetailCustomerName.Text = "ชื่อ :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 42);
            this.label2.TabIndex = 1;
            this.label2.Text = "ข้อมูลลูกค้า";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1698, 31);
            this.panel3.TabIndex = 1;
            // 
            // Form_CustomerManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.ClientSize = new System.Drawing.Size(1698, 1053);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.Panelcustomerinformation);
            this.Controls.Add(this.Panelcustomer);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_CustomerManagement";
            this.Text = "Form_CustomerManagement";
            this.Panelcustomer.ResumeLayout(false);
            this.Panelcustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.Panelcustomerinformation.ResumeLayout(false);
            this.Panelcustomerinformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel Panelcustomer;
        private System.Windows.Forms.Panel Panelcustomerinformation;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private RoundedTextBox txtSearchCustomer;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.DataGridView dgvCustomerList;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTotalOrders;
        private System.Windows.Forms.Label lblDetailAddress;
        private System.Windows.Forms.Label lblDetailEmail;
        private System.Windows.Forms.Label lblDetailPhone;
        private System.Windows.Forms.Label lblDetailCustomerName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvCustomerOrders;
        private RoundedTextBox txtCustomerName;
        private RoundedTextBox txtCustomerEmail;
        private RoundedTextBox txtCustomerAddress;
        private RoundedTextBox txtCustomerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOrderTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOrderStatus;
    }
}