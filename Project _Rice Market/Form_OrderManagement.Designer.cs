namespace Project__Rice_Market
{
    partial class Form_OrderManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_OrderManagement));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtSearchOrder = new Project__Rice_Market.RoundedTextBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvOrderList = new System.Windows.Forms.DataGridView();
            this.ColOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPaymentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPaymentStatusDetail = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnEditOrder = new System.Windows.Forms.Button();
            this.btnPrintInvoice = new System.Windows.Forms.Button();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.ColProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSubTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOrderStatusDetail = new System.Windows.Forms.Label();
            this.lblTotalAmountDetail = new System.Windows.Forms.Label();
            this.lblOrderDateDetail = new System.Windows.Forms.Label();
            this.lblCustomerNameDetail = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderList)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.cmbStatusFilter);
            this.panelTop.Controls.Add(this.txtSearchOrder);
            this.panelTop.Controls.Add(this.pictureBox6);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1698, 82);
            this.panelTop.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.label2.Location = new System.Drawing.Point(1126, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 36);
            this.label2.TabIndex = 31;
            this.label2.Text = "กรองสถานะ :";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "ทั้งหมด 💖",
            "รอชำระเงิน ⏳",
            "กำลังจัดส่ง 🚚",
            "สำเร็จแล้ว ✅",
            "ยกเลิก ❌"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(1306, 27);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(157, 34);
            this.cmbStatusFilter.TabIndex = 30;
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.BorderColor = System.Drawing.Color.LightGray;
            this.txtSearchOrder.BorderRadius = 10;
            this.txtSearchOrder.BorderSize = 1;
            this.txtSearchOrder.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchOrder.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrder.Location = new System.Drawing.Point(531, 22);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(449, 36);
            this.txtSearchOrder.TabIndex = 29;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(1002, 15);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(37, 55);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 28;
            this.pictureBox6.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.label1.Location = new System.Drawing.Point(247, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "ออเดอร์ / ชื่อลูกค้า :";
            // 
            // dgvOrderList
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvOrderList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.dgvOrderList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrderList.ColumnHeadersHeight = 28;
            this.dgvOrderList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColOrderID,
            this.ColCustomerName,
            this.ColDate,
            this.ColTotal,
            this.ColPaymentStatus,
            this.ColStatus});
            this.dgvOrderList.Location = new System.Drawing.Point(22, 133);
            this.dgvOrderList.Name = "dgvOrderList";
            this.dgvOrderList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvOrderList.RowHeadersVisible = false;
            this.dgvOrderList.RowHeadersWidth = 62;
            this.dgvOrderList.RowTemplate.Height = 28;
            this.dgvOrderList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderList.Size = new System.Drawing.Size(861, 857);
            this.dgvOrderList.TabIndex = 1;
            this.dgvOrderList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderList_CellClick);
            this.dgvOrderList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderList_CellContentClick);
            this.dgvOrderList.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvOrderList_CellFormatting);
            // 
            // ColOrderID
            // 
            this.ColOrderID.HeaderText = "ID";
            this.ColOrderID.MinimumWidth = 8;
            this.ColOrderID.Name = "ColOrderID";
            this.ColOrderID.Width = 150;
            // 
            // ColCustomerName
            // 
            this.ColCustomerName.HeaderText = "ลูกค้า";
            this.ColCustomerName.MinimumWidth = 8;
            this.ColCustomerName.Name = "ColCustomerName";
            this.ColCustomerName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColCustomerName.Width = 250;
            // 
            // ColDate
            // 
            this.ColDate.HeaderText = "วันที่";
            this.ColDate.MinimumWidth = 8;
            this.ColDate.Name = "ColDate";
            this.ColDate.Width = 190;
            // 
            // ColTotal
            // 
            this.ColTotal.HeaderText = "ยอดรวม";
            this.ColTotal.MinimumWidth = 8;
            this.ColTotal.Name = "ColTotal";
            this.ColTotal.Width = 150;
            // 
            // ColPaymentStatus
            // 
            this.ColPaymentStatus.HeaderText = "การเงิน";
            this.ColPaymentStatus.MinimumWidth = 8;
            this.ColPaymentStatus.Name = "ColPaymentStatus";
            this.ColPaymentStatus.Width = 150;
            // 
            // ColStatus
            // 
            this.ColStatus.HeaderText = "สถานะ";
            this.ColStatus.MinimumWidth = 8;
            this.ColStatus.Name = "ColStatus";
            this.ColStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColStatus.Width = 150;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 36);
            this.label3.TabIndex = 2;
            this.label3.Text = "ออเดอร์รอการดูแล";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblPaymentStatusDetail);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.btnCancelOrder);
            this.panel1.Controls.Add(this.btnEditOrder);
            this.panel1.Controls.Add(this.btnPrintInvoice);
            this.panel1.Controls.Add(this.dgvOrderDetails);
            this.panel1.Controls.Add(this.lblOrderStatusDetail);
            this.panel1.Controls.Add(this.lblTotalAmountDetail);
            this.panel1.Controls.Add(this.lblOrderDateDetail);
            this.panel1.Controls.Add(this.lblCustomerNameDetail);
            this.panel1.Location = new System.Drawing.Point(914, 143);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(764, 847);
            this.panel1.TabIndex = 3;
            // 
            // lblPaymentStatusDetail
            // 
            this.lblPaymentStatusDetail.AutoSize = true;
            this.lblPaymentStatusDetail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentStatusDetail.Location = new System.Drawing.Point(515, 59);
            this.lblPaymentStatusDetail.Name = "lblPaymentStatusDetail";
            this.lblPaymentStatusDetail.Size = new System.Drawing.Size(84, 31);
            this.lblPaymentStatusDetail.TabIndex = 33;
            this.lblPaymentStatusDetail.Text = "การเงิน :";
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ทั้งหมด 💖",
            "รอชำระเงิน ⏳",
            "กำลังจัดส่ง 🚚",
            "สำเร็จแล้ว ✅",
            "ยกเลิก ❌"});
            this.comboBox1.Location = new System.Drawing.Point(505, 14);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(134, 34);
            this.comboBox1.TabIndex = 32;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnCancelOrder.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnCancelOrder.Location = new System.Drawing.Point(505, 758);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(174, 59);
            this.btnCancelOrder.TabIndex = 8;
            this.btnCancelOrder.Text = "ยกเลิกออเดอร์  ❌";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnEditOrder
            // 
            this.btnEditOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnEditOrder.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnEditOrder.Location = new System.Drawing.Point(98, 758);
            this.btnEditOrder.Name = "btnEditOrder";
            this.btnEditOrder.Size = new System.Drawing.Size(170, 59);
            this.btnEditOrder.TabIndex = 7;
            this.btnEditOrder.Text = "แก้ไขออเดอร์ ✏️";
            this.btnEditOrder.UseVisualStyleBackColor = false;
            this.btnEditOrder.Click += new System.EventHandler(this.btnEditOrder_Click);
            // 
            // btnPrintInvoice
            // 
            this.btnPrintInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnPrintInvoice.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnPrintInvoice.Location = new System.Drawing.Point(290, 758);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.Size = new System.Drawing.Size(196, 59);
            this.btnPrintInvoice.TabIndex = 6;
            this.btnPrintInvoice.Text = "พิมพ์ใบเสร็จ 🖨️";
            this.btnPrintInvoice.UseVisualStyleBackColor = false;
            this.btnPrintInvoice.Click += new System.EventHandler(this.btnPrintInvoice_Click);
            // 
            // dgvOrderDetails
            // 
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvOrderDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrderDetails.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.dgvOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColProductName,
            this.ColPrice,
            this.ColQuantity,
            this.ColSubTotal});
            this.dgvOrderDetails.Location = new System.Drawing.Point(46, 107);
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.RowHeadersVisible = false;
            this.dgvOrderDetails.RowHeadersWidth = 62;
            this.dgvOrderDetails.RowTemplate.Height = 28;
            this.dgvOrderDetails.Size = new System.Drawing.Size(674, 623);
            this.dgvOrderDetails.TabIndex = 4;
            this.dgvOrderDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderDetails_CellContentClick);
            // 
            // ColProductName
            // 
            this.ColProductName.DataPropertyName = "product_name";
            this.ColProductName.HeaderText = "สินค้า";
            this.ColProductName.MinimumWidth = 8;
            this.ColProductName.Name = "ColProductName";
            this.ColProductName.Width = 250;
            // 
            // ColPrice
            // 
            this.ColPrice.DataPropertyName = "price_at_order";
            this.ColPrice.HeaderText = "ราคา";
            this.ColPrice.MinimumWidth = 8;
            this.ColPrice.Name = "ColPrice";
            this.ColPrice.Width = 150;
            // 
            // ColQuantity
            // 
            this.ColQuantity.DataPropertyName = "quantity";
            this.ColQuantity.HeaderText = "จำนวน";
            this.ColQuantity.MinimumWidth = 8;
            this.ColQuantity.Name = "ColQuantity";
            this.ColQuantity.Width = 150;
            // 
            // ColSubTotal
            // 
            this.ColSubTotal.DataPropertyName = "subtotal";
            this.ColSubTotal.HeaderText = "รวม";
            this.ColSubTotal.MinimumWidth = 8;
            this.ColSubTotal.Name = "ColSubTotal";
            this.ColSubTotal.Width = 150;
            // 
            // lblOrderStatusDetail
            // 
            this.lblOrderStatusDetail.AutoSize = true;
            this.lblOrderStatusDetail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderStatusDetail.Location = new System.Drawing.Point(344, 13);
            this.lblOrderStatusDetail.Name = "lblOrderStatusDetail";
            this.lblOrderStatusDetail.Size = new System.Drawing.Size(137, 31);
            this.lblOrderStatusDetail.TabIndex = 3;
            this.lblOrderStatusDetail.Text = "สถานะปัจจุบัน :";
            // 
            // lblTotalAmountDetail
            // 
            this.lblTotalAmountDetail.AutoSize = true;
            this.lblTotalAmountDetail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmountDetail.Location = new System.Drawing.Point(283, 59);
            this.lblTotalAmountDetail.Name = "lblTotalAmountDetail";
            this.lblTotalAmountDetail.Size = new System.Drawing.Size(91, 31);
            this.lblTotalAmountDetail.TabIndex = 2;
            this.lblTotalAmountDetail.Text = "ยอดรวม :";
            // 
            // lblOrderDateDetail
            // 
            this.lblOrderDateDetail.AutoSize = true;
            this.lblOrderDateDetail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderDateDetail.Location = new System.Drawing.Point(16, 59);
            this.lblOrderDateDetail.Name = "lblOrderDateDetail";
            this.lblOrderDateDetail.Size = new System.Drawing.Size(81, 31);
            this.lblOrderDateDetail.TabIndex = 1;
            this.lblOrderDateDetail.Text = "วันที่สั่ง :";
            // 
            // lblCustomerNameDetail
            // 
            this.lblCustomerNameDetail.AutoSize = true;
            this.lblCustomerNameDetail.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerNameDetail.Location = new System.Drawing.Point(12, 13);
            this.lblCustomerNameDetail.Name = "lblCustomerNameDetail";
            this.lblCustomerNameDetail.Size = new System.Drawing.Size(95, 31);
            this.lblCustomerNameDetail.TabIndex = 0;
            this.lblCustomerNameDetail.Text = "ชื่อลูกค้า :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(977, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 36);
            this.label4.TabIndex = 4;
            this.label4.Text = "รายละเอียดออเดอร์";
            // 
            // Form_OrderManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1698, 1053);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvOrderList);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_OrderManagement";
            this.Text = "Form_OrderManagement";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderList)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox6;
        private RoundedTextBox txtSearchOrder;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvOrderList;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCustomerNameDetail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTotalAmountDetail;
        private System.Windows.Forms.Label lblOrderDateDetail;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
        private System.Windows.Forms.Label lblOrderStatusDetail;
        private System.Windows.Forms.Button btnPrintInvoice;
        private System.Windows.Forms.Button btnEditOrder;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPaymentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColStatus;
        private System.Windows.Forms.Label lblPaymentStatusDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSubTotal;
    }
}