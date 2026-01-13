namespace Project__Rice_Market
{
    partial class Form_Reports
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
            this.tcReports = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNetProfit = new System.Windows.Forms.TextBox();
            this.txtTotalBills = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTotalSales = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Optional = new System.Windows.Forms.ComboBox();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.btnRunSalesReport = new System.Windows.Forms.Button();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dgvSalesData = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Rank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantitySold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nudTopN = new System.Windows.Forms.NumericUpDown();
            this.lblTopN = new System.Windows.Forms.Label();
            this.btnRunBestSeller = new System.Windows.Forms.Button();
            this.cmbReportPeriod = new System.Windows.Forms.ComboBox();
            this.dgvBestSellers = new System.Windows.Forms.DataGridView();
            this.tcReports.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesData)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTopN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBestSellers)).BeginInit();
            this.SuspendLayout();
            // 
            // tcReports
            // 
            this.tcReports.Controls.Add(this.tabPage1);
            this.tcReports.Controls.Add(this.tabPage2);
            this.tcReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcReports.Location = new System.Drawing.Point(0, 0);
            this.tcReports.Name = "tcReports";
            this.tcReports.SelectedIndex = 0;
            this.tcReports.Size = new System.Drawing.Size(1698, 1057);
            this.tcReports.TabIndex = 25;
            this.tcReports.Tag = "";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txtNetProfit);
            this.tabPage1.Controls.Add(this.txtTotalBills);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txtTotalSales);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.Optional);
            this.tabPage1.Controls.Add(this.lblTotalSales);
            this.tabPage1.Controls.Add(this.btnRunSalesReport);
            this.tabPage1.Controls.Add(this.dtpEndDate);
            this.tabPage1.Controls.Add(this.lblEndDate);
            this.tabPage1.Controls.Add(this.dtpStartDate);
            this.tabPage1.Controls.Add(this.lblStartDate);
            this.tabPage1.Controls.Add(this.dgvSalesData);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1690, 1024);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Tag = "ยอดขายรวม";
            this.tabPage1.Text = "ยอดขายรวม";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(590, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 32);
            this.label3.TabIndex = 13;
            this.label3.Text = "กำไรสุทธิ :";
            // 
            // txtNetProfit
            // 
            this.txtNetProfit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNetProfit.Location = new System.Drawing.Point(683, 258);
            this.txtNetProfit.Name = "txtNetProfit";
            this.txtNetProfit.ReadOnly = true;
            this.txtNetProfit.Size = new System.Drawing.Size(327, 39);
            this.txtNetProfit.TabIndex = 12;
            // 
            // txtTotalBills
            // 
            this.txtTotalBills.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalBills.Location = new System.Drawing.Point(1222, 127);
            this.txtTotalBills.Name = "txtTotalBills";
            this.txtTotalBills.ReadOnly = true;
            this.txtTotalBills.Size = new System.Drawing.Size(327, 39);
            this.txtTotalBills.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1105, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(221, 32);
            this.label2.TabIndex = 10;
            this.label2.Text = "จำนวนบิลที่ขายได้ :";
            // 
            // txtTotalSales
            // 
            this.txtTotalSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalSales.Location = new System.Drawing.Point(683, 127);
            this.txtTotalSales.Name = "txtTotalSales";
            this.txtTotalSales.ReadOnly = true;
            this.txtTotalSales.Size = new System.Drawing.Size(327, 39);
            this.txtTotalSales.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(81, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 32);
            this.label1.TabIndex = 8;
            this.label1.Tag = "";
            this.label1.Text = "ช่วงเวลา :";
            // 
            // Optional
            // 
            this.Optional.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Optional.FormattingEnabled = true;
            this.Optional.Items.AddRange(new object[] {
            "วันนี้",
            "เมื่อวาน",
            "สัปดาห์นี้",
            "เดือนนี้",
            "ปีนี้",
            "กำหนดเอง"});
            this.Optional.Location = new System.Drawing.Point(135, 127);
            this.Optional.Name = "Optional";
            this.Optional.Size = new System.Drawing.Size(254, 37);
            this.Optional.TabIndex = 7;
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.lblTotalSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSales.Location = new System.Drawing.Point(590, 74);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(244, 32);
            this.lblTotalSales.TabIndex = 5;
            this.lblTotalSales.Text = "ยอดขายรวมทั้งหมด : ";
            // 
            // btnRunSalesReport
            // 
            this.btnRunSalesReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(162)))), ((int)(((byte)(2)))));
            this.btnRunSalesReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnRunSalesReport.Location = new System.Drawing.Point(982, 390);
            this.btnRunSalesReport.Name = "btnRunSalesReport";
            this.btnRunSalesReport.Size = new System.Drawing.Size(133, 54);
            this.btnRunSalesReport.TabIndex = 4;
            this.btnRunSalesReport.Text = "ดึงรายงาน";
            this.btnRunSalesReport.UseVisualStyleBackColor = false;
            this.btnRunSalesReport.Click += new System.EventHandler(this.btnRunSalesReport_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(135, 390);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(254, 35);
            this.dtpEndDate.TabIndex = 3;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(81, 329);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(103, 32);
            this.lblEndDate.TabIndex = 2;
            this.lblEndDate.Text = "ถึงวันที่ :";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(135, 258);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(254, 35);
            this.dtpStartDate.TabIndex = 1;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(81, 202);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(147, 32);
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "วันที่เริ่มต้น :";
            // 
            // dgvSalesData
            // 
            this.dgvSalesData.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvSalesData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesData.Location = new System.Drawing.Point(3, 3);
            this.dgvSalesData.Name = "dgvSalesData";
            this.dgvSalesData.RowHeadersWidth = 62;
            this.dgvSalesData.RowTemplate.Height = 28;
            this.dgvSalesData.Size = new System.Drawing.Size(1684, 1018);
            this.dgvSalesData.TabIndex = 6;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Controls.Add(this.nudTopN);
            this.tabPage2.Controls.Add(this.lblTopN);
            this.tabPage2.Controls.Add(this.btnRunBestSeller);
            this.tabPage2.Controls.Add(this.cmbReportPeriod);
            this.tabPage2.Controls.Add(this.dgvBestSellers);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1690, 1024);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "สินค้าขายดี";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Rank,
            this.ID,
            this.ProductName,
            this.QuantitySold,
            this.TotalSales});
            this.dataGridView1.Location = new System.Drawing.Point(223, 212);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1175, 478);
            this.dataGridView1.TabIndex = 6;
            // 
            // Rank
            // 
            this.Rank.HeaderText = "อันดับ";
            this.Rank.MinimumWidth = 8;
            this.Rank.Name = "Rank";
            this.Rank.Width = 150;
            // 
            // ID
            // 
            this.ID.HeaderText = "รหัสสินค้า";
            this.ID.MinimumWidth = 8;
            this.ID.Name = "ID";
            this.ID.Width = 150;
            // 
            // ProductName
            // 
            this.ProductName.HeaderText = "ชื่อสินค้า";
            this.ProductName.MinimumWidth = 8;
            this.ProductName.Name = "ProductName";
            this.ProductName.Width = 150;
            // 
            // QuantitySold
            // 
            this.QuantitySold.HeaderText = "จำนวนที่ขายได้";
            this.QuantitySold.MinimumWidth = 8;
            this.QuantitySold.Name = "QuantitySold";
            this.QuantitySold.Width = 150;
            // 
            // TotalSales
            // 
            this.TotalSales.HeaderText = "ยอดขายรวมจากสินค้านี้";
            this.TotalSales.MinimumWidth = 8;
            this.TotalSales.Name = "TotalSales";
            this.TotalSales.Width = 250;
            // 
            // nudTopN
            // 
            this.nudTopN.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudTopN.Location = new System.Drawing.Point(572, 58);
            this.nudTopN.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTopN.Name = "nudTopN";
            this.nudTopN.Size = new System.Drawing.Size(120, 39);
            this.nudTopN.TabIndex = 5;
            this.nudTopN.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblTopN
            // 
            this.lblTopN.AutoSize = true;
            this.lblTopN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.lblTopN.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopN.Location = new System.Drawing.Point(488, 60);
            this.lblTopN.Name = "lblTopN";
            this.lblTopN.Size = new System.Drawing.Size(78, 32);
            this.lblTopN.TabIndex = 4;
            this.lblTopN.Text = "Top :";
            // 
            // btnRunBestSeller
            // 
            this.btnRunBestSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(162)))), ((int)(((byte)(2)))));
            this.btnRunBestSeller.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnRunBestSeller.Location = new System.Drawing.Point(795, 52);
            this.btnRunBestSeller.Name = "btnRunBestSeller";
            this.btnRunBestSeller.Size = new System.Drawing.Size(167, 57);
            this.btnRunBestSeller.TabIndex = 2;
            this.btnRunBestSeller.Text = "ดึงรายงาน";
            this.btnRunBestSeller.UseVisualStyleBackColor = false;
            this.btnRunBestSeller.Click += new System.EventHandler(this.btnRunBestSeller_Click);
            // 
            // cmbReportPeriod
            // 
            this.cmbReportPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbReportPeriod.FormattingEnabled = true;
            this.cmbReportPeriod.Items.AddRange(new object[] {
            "7 วันล่าสุด",
            "เดือนนี้",
            "ปีนี้",
            "ทั้งหมด"});
            this.cmbReportPeriod.Location = new System.Drawing.Point(181, 60);
            this.cmbReportPeriod.Name = "cmbReportPeriod";
            this.cmbReportPeriod.Size = new System.Drawing.Size(202, 37);
            this.cmbReportPeriod.TabIndex = 1;
            this.cmbReportPeriod.Text = "เลือกช่วงเวลา :";
            this.cmbReportPeriod.SelectedIndexChanged += new System.EventHandler(this.cmbReportPeriod_SelectedIndexChanged);
            // 
            // dgvBestSellers
            // 
            this.dgvBestSellers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvBestSellers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBestSellers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBestSellers.Location = new System.Drawing.Point(3, 3);
            this.dgvBestSellers.Name = "dgvBestSellers";
            this.dgvBestSellers.RowHeadersWidth = 62;
            this.dgvBestSellers.RowTemplate.Height = 28;
            this.dgvBestSellers.Size = new System.Drawing.Size(1684, 1018);
            this.dgvBestSellers.TabIndex = 3;
            // 
            // Form_Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.ClientSize = new System.Drawing.Size(1698, 1057);
            this.Controls.Add(this.tcReports);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Reports";
            this.Text = "Form_Reports";
            this.tcReports.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesData)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTopN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBestSellers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tcReports;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Button btnRunSalesReport;
        private System.Windows.Forms.DataGridView dgvSalesData;
        private System.Windows.Forms.ComboBox cmbReportPeriod;
        private System.Windows.Forms.Label lblTopN;
        private System.Windows.Forms.Button btnRunBestSeller;
        private System.Windows.Forms.DataGridView dgvBestSellers;
        private System.Windows.Forms.NumericUpDown nudTopN;
        private System.Windows.Forms.ComboBox Optional;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTotalSales;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNetProfit;
        private System.Windows.Forms.TextBox txtTotalBills;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rank;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantitySold;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalSales;
    }
}