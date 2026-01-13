namespace Project__Rice_Market
{
    partial class Form_SelectProducts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_SelectProducts));
            this.tblMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlProductSelection = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.txtSearch = new Project__Rice_Market.RoundedTextBox();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.cmbSortFilter = new System.Windows.Forms.ComboBox();
            this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.pnlSelectedProducts = new System.Windows.Forms.Panel();
            this.txtSelectedCount = new Project__Rice_Market.RoundedTextBox();
            this.btnCancelSelection = new System.Windows.Forms.Button();
            this.btnSaveSelected = new System.Windows.Forms.Button();
            this.dgvSelectedProducts = new System.Windows.Forms.DataGridView();
            this.ColImage = new System.Windows.Forms.DataGridViewImageColumn();
            this.ColDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColImageSelected = new System.Windows.Forms.DataGridViewImageColumn();
            this.ColDetailSelected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRemoveIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.ColProductIdSelected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblMainLayout.SuspendLayout();
            this.pnlProductSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.pnlSelectedProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectedProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // tblMainLayout
            // 
            this.tblMainLayout.ColumnCount = 2;
            this.tblMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblMainLayout.Controls.Add(this.pnlProductSelection, 0, 0);
            this.tblMainLayout.Controls.Add(this.pnlSelectedProducts, 1, 0);
            this.tblMainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMainLayout.Location = new System.Drawing.Point(0, 0);
            this.tblMainLayout.Name = "tblMainLayout";
            this.tblMainLayout.RowCount = 1;
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1053F));
            this.tblMainLayout.Size = new System.Drawing.Size(1698, 1053);
            this.tblMainLayout.TabIndex = 0;
            // 
            // pnlProductSelection
            // 
            this.pnlProductSelection.Controls.Add(this.pictureBox2);
            this.pnlProductSelection.Controls.Add(this.txtSearch);
            this.pnlProductSelection.Controls.Add(this.dgvProductList);
            this.pnlProductSelection.Controls.Add(this.label1);
            this.pnlProductSelection.Controls.Add(this.chkSelectAll);
            this.pnlProductSelection.Controls.Add(this.pictureBox6);
            this.pnlProductSelection.Controls.Add(this.cmbSortFilter);
            this.pnlProductSelection.Controls.Add(this.cmbCategoryFilter);
            this.pnlProductSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductSelection.Location = new System.Drawing.Point(3, 3);
            this.pnlProductSelection.Name = "pnlProductSelection";
            this.pnlProductSelection.Size = new System.Drawing.Size(843, 1047);
            this.pnlProductSelection.TabIndex = 0;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(26, 14);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 56);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 34;
            this.pictureBox2.TabStop = false;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderColor = System.Drawing.Color.LightGray;
            this.txtSearch.BorderRadius = 10;
            this.txtSearch.BorderSize = 1;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(89, 124);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(378, 41);
            this.txtSearch.TabIndex = 33;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgvProductList
            // 
            this.dgvProductList.AllowUserToAddRows = false;
            this.dgvProductList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.dgvProductList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvProductList.ColumnHeadersHeight = 34;
            this.dgvProductList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColImage,
            this.ColDetail,
            this.ColSelect,
            this.ColProductId});
            this.dgvProductList.GridColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvProductList.ImeMode = System.Windows.Forms.ImeMode.Katakana;
            this.dgvProductList.Location = new System.Drawing.Point(40, 237);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.RowHeadersWidth = 62;
            this.dgvProductList.RowTemplate.Height = 80;
            this.dgvProductList.Size = new System.Drawing.Size(749, 719);
            this.dgvProductList.TabIndex = 31;
            this.dgvProductList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(66, 196);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 50);
            this.label1.TabIndex = 30;
            this.label1.Text = "ตารางแสดงรายการสินค้าทั้งหมด  :\r\n\r\n";
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelectAll.Location = new System.Drawing.Point(334, 196);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(165, 29);
            this.chkSelectAll.TabIndex = 29;
            this.chkSelectAll.Text = "เลือกสินค้าทั้งหมด";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(473, 127);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(31, 36);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 28;
            this.pictureBox6.TabStop = false;
            // 
            // cmbSortFilter
            // 
            this.cmbSortFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSortFilter.FormattingEnabled = true;
            this.cmbSortFilter.Items.AddRange(new object[] {
            "ข้าวเจ้า",
            "ข้าวเหนียว",
            "ข้าวไม่ขัดสี",
            "ยุโรป",
            "เอเชียตะวันออก",
            "เอเชียใต้",
            "ตะวันออกเฉียงใต้",
            "เมล็ดข้าวเจ้า",
            "เมล็ดข้าวเหนียว",
            "ชุดทดลองปลูก",
            "ผลิตภัณพ์สุขภาพจากข้าว",
            "ข้าวแปรรูป",
            "สินค้าเพื่อความงาม",
            "อาหารสัตว์และปุ๋ย"});
            this.cmbSortFilter.Location = new System.Drawing.Point(419, 64);
            this.cmbSortFilter.Name = "cmbSortFilter";
            this.cmbSortFilter.Size = new System.Drawing.Size(202, 34);
            this.cmbSortFilter.TabIndex = 1;
            this.cmbSortFilter.Text = "ประเภท";
            // 
            // cmbCategoryFilter
            // 
            this.cmbCategoryFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategoryFilter.FormattingEnabled = true;
            this.cmbCategoryFilter.Items.AddRange(new object[] {
            "ข้าวสำหรับปลูก",
            "ข้าวสำหรับบริโภค",
            "ผลิตภัณฑ์ที่ทำจากข้าว"});
            this.cmbCategoryFilter.Location = new System.Drawing.Point(150, 65);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(242, 34);
            this.cmbCategoryFilter.TabIndex = 0;
            this.cmbCategoryFilter.Text = "หมวดหมู่";
            this.cmbCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCategoryFilter_SelectedIndexChanged);
            // 
            // pnlSelectedProducts
            // 
            this.pnlSelectedProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.pnlSelectedProducts.Controls.Add(this.txtSelectedCount);
            this.pnlSelectedProducts.Controls.Add(this.btnCancelSelection);
            this.pnlSelectedProducts.Controls.Add(this.btnSaveSelected);
            this.pnlSelectedProducts.Controls.Add(this.dgvSelectedProducts);
            this.pnlSelectedProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSelectedProducts.Location = new System.Drawing.Point(852, 3);
            this.pnlSelectedProducts.Name = "pnlSelectedProducts";
            this.pnlSelectedProducts.Size = new System.Drawing.Size(843, 1047);
            this.pnlSelectedProducts.TabIndex = 1;
            // 
            // txtSelectedCount
            // 
            this.txtSelectedCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.txtSelectedCount.BorderColor = System.Drawing.Color.LightGray;
            this.txtSelectedCount.BorderRadius = 10;
            this.txtSelectedCount.BorderSize = 1;
            this.txtSelectedCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSelectedCount.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedCount.Location = new System.Drawing.Point(111, 52);
            this.txtSelectedCount.Name = "txtSelectedCount";
            this.txtSelectedCount.Size = new System.Drawing.Size(610, 46);
            this.txtSelectedCount.TabIndex = 35;
            this.txtSelectedCount.Text = "สินค้าที่เลือก";
            this.txtSelectedCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCancelSelection
            // 
            this.btnCancelSelection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnCancelSelection.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelSelection.Location = new System.Drawing.Point(341, 978);
            this.btnCancelSelection.Name = "btnCancelSelection";
            this.btnCancelSelection.Size = new System.Drawing.Size(114, 46);
            this.btnCancelSelection.TabIndex = 35;
            this.btnCancelSelection.Text = "ยกเลิก";
            this.btnCancelSelection.UseVisualStyleBackColor = false;
            this.btnCancelSelection.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSaveSelected
            // 
            this.btnSaveSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnSaveSelected.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSelected.Location = new System.Drawing.Point(472, 978);
            this.btnSaveSelected.Name = "btnSaveSelected";
            this.btnSaveSelected.Size = new System.Drawing.Size(142, 46);
            this.btnSaveSelected.TabIndex = 34;
            this.btnSaveSelected.Text = "เพิ่มสินค้าร่วมรายการ";
            this.btnSaveSelected.UseVisualStyleBackColor = false;
            this.btnSaveSelected.Click += new System.EventHandler(this.btnSaveSelected_Click);
            // 
            // dgvSelectedProducts
            // 
            this.dgvSelectedProducts.AllowUserToAddRows = false;
            this.dgvSelectedProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.dgvSelectedProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSelectedProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvSelectedProducts.ColumnHeadersHeight = 34;
            this.dgvSelectedProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColImageSelected,
            this.ColDetailSelected,
            this.ColRemoveIcon,
            this.ColProductIdSelected});
            this.dgvSelectedProducts.ImeMode = System.Windows.Forms.ImeMode.Katakana;
            this.dgvSelectedProducts.Location = new System.Drawing.Point(51, 116);
            this.dgvSelectedProducts.Name = "dgvSelectedProducts";
            this.dgvSelectedProducts.RowHeadersVisible = false;
            this.dgvSelectedProducts.RowHeadersWidth = 62;
            this.dgvSelectedProducts.RowTemplate.Height = 28;
            this.dgvSelectedProducts.Size = new System.Drawing.Size(736, 799);
            this.dgvSelectedProducts.TabIndex = 1;
            this.dgvSelectedProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSelectedProducts_CellContentClick);
            // 
            // ColImage
            // 
            this.ColImage.HeaderText = "รูป";
            this.ColImage.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.ColImage.MinimumWidth = 8;
            this.ColImage.Name = "ColImage";
            this.ColImage.Width = 150;
            // 
            // ColDetail
            // 
            this.ColDetail.HeaderText = "ชื่อสินค้า / รายละเอียด";
            this.ColDetail.MinimumWidth = 8;
            this.ColDetail.Name = "ColDetail";
            this.ColDetail.Width = 390;
            // 
            // ColSelect
            // 
            this.ColSelect.HeaderText = "สินค้าที่เลือก";
            this.ColSelect.MinimumWidth = 8;
            this.ColSelect.Name = "ColSelect";
            this.ColSelect.Width = 150;
            // 
            // ColProductId
            // 
            this.ColProductId.HeaderText = "รหัสสินค้า";
            this.ColProductId.MinimumWidth = 8;
            this.ColProductId.Name = "ColProductId";
            this.ColProductId.Visible = false;
            this.ColProductId.Width = 150;
            // 
            // ColImageSelected
            // 
            this.ColImageSelected.HeaderText = "รูป";
            this.ColImageSelected.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.ColImageSelected.MinimumWidth = 8;
            this.ColImageSelected.Name = "ColImageSelected";
            this.ColImageSelected.Width = 250;
            // 
            // ColDetailSelected
            // 
            this.ColDetailSelected.HeaderText = "ชื่อสินค้า/รายละเอียด";
            this.ColDetailSelected.MinimumWidth = 8;
            this.ColDetailSelected.Name = "ColDetailSelected";
            this.ColDetailSelected.Width = 350;
            // 
            // ColRemoveIcon
            // 
            this.ColRemoveIcon.HeaderText = "🗑️";
            this.ColRemoveIcon.MinimumWidth = 8;
            this.ColRemoveIcon.Name = "ColRemoveIcon";
            this.ColRemoveIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColRemoveIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColRemoveIcon.Width = 150;
            // 
            // ColProductIdSelected
            // 
            this.ColProductIdSelected.HeaderText = "Column1";
            this.ColProductIdSelected.MinimumWidth = 8;
            this.ColProductIdSelected.Name = "ColProductIdSelected";
            this.ColProductIdSelected.Visible = false;
            this.ColProductIdSelected.Width = 150;
            // 
            // Form_SelectProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1698, 1053);
            this.Controls.Add(this.tblMainLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_SelectProducts";
            this.Text = "Form_SelectProducts";
            this.tblMainLayout.ResumeLayout(false);
            this.pnlProductSelection.ResumeLayout(false);
            this.pnlProductSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.pnlSelectedProducts.ResumeLayout(false);
            this.pnlSelectedProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectedProducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMainLayout;
        private System.Windows.Forms.Panel pnlProductSelection;
        private System.Windows.Forms.Panel pnlSelectedProducts;
        private System.Windows.Forms.ComboBox cmbSortFilter;
        private System.Windows.Forms.ComboBox cmbCategoryFilter;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.DataGridView dgvProductList;
        private System.Windows.Forms.Button btnCancelSelection;
        private System.Windows.Forms.Button btnSaveSelected;
        private System.Windows.Forms.DataGridView dgvSelectedProducts;
        private RoundedTextBox txtSearch;
        private System.Windows.Forms.PictureBox pictureBox2;
        private RoundedTextBox txtSelectedCount;
        private System.Windows.Forms.DataGridViewImageColumn ColImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDetail;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProductId;
        private System.Windows.Forms.DataGridViewImageColumn ColImageSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDetailSelected;
        private System.Windows.Forms.DataGridViewImageColumn ColRemoveIcon;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProductIdSelected;
    }
}