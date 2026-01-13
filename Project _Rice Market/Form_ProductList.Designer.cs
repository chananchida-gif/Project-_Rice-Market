namespace Project__Rice_Market
{
    partial class Form_ProductList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_ProductList));
            this.tblMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBoxtype = new System.Windows.Forms.ComboBox();
            this.txtSearchQuery = new Project__Rice_Market.RoundedTextBox();
            this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.btnChangeImage = new System.Windows.Forms.Button();
            this.cmbUnitMeasureEdit = new System.Windows.Forms.ComboBox();
            this.dtpLastUpdatedEdit = new System.Windows.Forms.DateTimePicker();
            this.dtpDateAddedEdit = new System.Windows.Forms.DateTimePicker();
            this.dtpExpiryEdit = new System.Windows.Forms.DateTimePicker();
            this.txtCostPerUnitEdit = new System.Windows.Forms.TextBox();
            this.txtStockEdit = new System.Windows.Forms.TextBox();
            this.txtTotalCostEdit = new System.Windows.Forms.TextBox();
            this.txtInitialStockEdit = new System.Windows.Forms.TextBox();
            this.txtPriceEdit = new System.Windows.Forms.TextBox();
            this.txtQuantityEdit = new System.Windows.Forms.TextBox();
            this.txtDescriptionEdit = new System.Windows.Forms.TextBox();
            this.txtBrandEdit = new System.Windows.Forms.TextBox();
            this.cmbCategoryEdit = new System.Windows.Forms.ComboBox();
            this.txtNameEdit = new System.Windows.Forms.TextBox();
            this.txtProductIdDisplay = new System.Windows.Forms.TextBox();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnUpdateProduct = new System.Windows.Forms.Button();
            this.lblCurrentEditTime = new System.Windows.Forms.Label();
            this.lblProductDateAdded = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pbImageEdit = new System.Windows.Forms.PictureBox();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.tblMainLayout.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            this.SuspendLayout();
            // 
            // tblMainLayout
            // 
            this.tblMainLayout.ColumnCount = 2;
            this.tblMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.00589F));
            this.tblMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.99411F));
            this.tblMainLayout.Controls.Add(this.panel1, 0, 0);
            this.tblMainLayout.Controls.Add(this.panel2, 0, 1);
            this.tblMainLayout.Controls.Add(this.dgvProductList, 1, 1);
            this.tblMainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMainLayout.Location = new System.Drawing.Point(0, 0);
            this.tblMainLayout.Name = "tblMainLayout";
            this.tblMainLayout.RowCount = 2;
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 83F));
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 529F));
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblMainLayout.Size = new System.Drawing.Size(1698, 1057);
            this.tblMainLayout.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.tblMainLayout.SetColumnSpan(this.panel1, 2);
            this.panel1.Controls.Add(this.comboBoxtype);
            this.panel1.Controls.Add(this.txtSearchQuery);
            this.panel1.Controls.Add(this.cmbCategoryFilter);
            this.panel1.Controls.Add(this.pictureBox6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1692, 77);
            this.panel1.TabIndex = 0;
            // 
            // comboBoxtype
            // 
            this.comboBoxtype.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxtype.FormattingEnabled = true;
            this.comboBoxtype.Items.AddRange(new object[] {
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
            this.comboBoxtype.Location = new System.Drawing.Point(1149, 26);
            this.comboBoxtype.Name = "comboBoxtype";
            this.comboBoxtype.Size = new System.Drawing.Size(184, 34);
            this.comboBoxtype.TabIndex = 39;
            this.comboBoxtype.Text = "ประเภท";
            // 
            // txtSearchQuery
            // 
            this.txtSearchQuery.BorderColor = System.Drawing.Color.LightGray;
            this.txtSearchQuery.BorderRadius = 10;
            this.txtSearchQuery.BorderSize = 1;
            this.txtSearchQuery.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchQuery.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchQuery.Location = new System.Drawing.Point(438, 20);
            this.txtSearchQuery.Name = "txtSearchQuery";
            this.txtSearchQuery.Size = new System.Drawing.Size(426, 41);
            this.txtSearchQuery.TabIndex = 38;
            // 
            // cmbCategoryFilter
            // 
            this.cmbCategoryFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategoryFilter.FormattingEnabled = true;
            this.cmbCategoryFilter.Items.AddRange(new object[] {
            "ข้าวสำหรับปลูก",
            "ข้าวสำหรับบริโภค",
            "ผลิตภัณฑ์ที่ทำจากข้าว"});
            this.cmbCategoryFilter.Location = new System.Drawing.Point(937, 26);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(184, 33);
            this.cmbCategoryFilter.TabIndex = 29;
            this.cmbCategoryFilter.Text = "หมวดหมู่";
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(870, 22);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(31, 36);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 27;
            this.pictureBox6.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.comboBox1);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnClearForm);
            this.panel2.Controls.Add(this.btnChangeImage);
            this.panel2.Controls.Add(this.cmbUnitMeasureEdit);
            this.panel2.Controls.Add(this.dtpLastUpdatedEdit);
            this.panel2.Controls.Add(this.dtpDateAddedEdit);
            this.panel2.Controls.Add(this.dtpExpiryEdit);
            this.panel2.Controls.Add(this.txtCostPerUnitEdit);
            this.panel2.Controls.Add(this.txtStockEdit);
            this.panel2.Controls.Add(this.txtTotalCostEdit);
            this.panel2.Controls.Add(this.txtInitialStockEdit);
            this.panel2.Controls.Add(this.txtPriceEdit);
            this.panel2.Controls.Add(this.txtQuantityEdit);
            this.panel2.Controls.Add(this.txtDescriptionEdit);
            this.panel2.Controls.Add(this.txtBrandEdit);
            this.panel2.Controls.Add(this.cmbCategoryEdit);
            this.panel2.Controls.Add(this.txtNameEdit);
            this.panel2.Controls.Add(this.txtProductIdDisplay);
            this.panel2.Controls.Add(this.btnDeleteProduct);
            this.panel2.Controls.Add(this.btnUpdateProduct);
            this.panel2.Controls.Add(this.lblCurrentEditTime);
            this.panel2.Controls.Add(this.lblProductDateAdded);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.pbImageEdit);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 86);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(928, 968);
            this.panel2.TabIndex = 1;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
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
            this.comboBox1.Location = new System.Drawing.Point(537, 165);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(329, 28);
            this.comboBox1.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(398, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 27);
            this.label1.TabIndex = 39;
            this.label1.Text = "ประเภท :";
            // 
            // btnClearForm
            // 
            this.btnClearForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnClearForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnClearForm.Location = new System.Drawing.Point(662, 896);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(121, 51);
            this.btnClearForm.TabIndex = 38;
            this.btnClearForm.Text = "ล้างข้อมูล";
            this.btnClearForm.UseVisualStyleBackColor = false;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click_1);
            // 
            // btnChangeImage
            // 
            this.btnChangeImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnChangeImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnChangeImage.Location = new System.Drawing.Point(110, 513);
            this.btnChangeImage.Name = "btnChangeImage";
            this.btnChangeImage.Size = new System.Drawing.Size(121, 46);
            this.btnChangeImage.TabIndex = 37;
            this.btnChangeImage.Text = "แก้ไขรูปภาพ";
            this.btnChangeImage.UseVisualStyleBackColor = false;
            this.btnChangeImage.Click += new System.EventHandler(this.btnChangeImage_Click);
            // 
            // cmbUnitMeasureEdit
            // 
            this.cmbUnitMeasureEdit.FormattingEnabled = true;
            this.cmbUnitMeasureEdit.Items.AddRange(new object[] {
            "กิโลกรัม",
            "ถัง",
            "กระสอบ",
            "ทัพพี"});
            this.cmbUnitMeasureEdit.Location = new System.Drawing.Point(529, 683);
            this.cmbUnitMeasureEdit.Name = "cmbUnitMeasureEdit";
            this.cmbUnitMeasureEdit.Size = new System.Drawing.Size(333, 28);
            this.cmbUnitMeasureEdit.TabIndex = 36;
            // 
            // dtpLastUpdatedEdit
            // 
            this.dtpLastUpdatedEdit.Location = new System.Drawing.Point(533, 411);
            this.dtpLastUpdatedEdit.Name = "dtpLastUpdatedEdit";
            this.dtpLastUpdatedEdit.Size = new System.Drawing.Size(331, 26);
            this.dtpLastUpdatedEdit.TabIndex = 35;
            // 
            // dtpDateAddedEdit
            // 
            this.dtpDateAddedEdit.Location = new System.Drawing.Point(533, 371);
            this.dtpDateAddedEdit.Name = "dtpDateAddedEdit";
            this.dtpDateAddedEdit.Size = new System.Drawing.Size(331, 26);
            this.dtpDateAddedEdit.TabIndex = 33;
            // 
            // dtpExpiryEdit
            // 
            this.dtpExpiryEdit.Location = new System.Drawing.Point(533, 334);
            this.dtpExpiryEdit.Name = "dtpExpiryEdit";
            this.dtpExpiryEdit.Size = new System.Drawing.Size(331, 26);
            this.dtpExpiryEdit.TabIndex = 32;
            // 
            // txtCostPerUnitEdit
            // 
            this.txtCostPerUnitEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCostPerUnitEdit.Location = new System.Drawing.Point(531, 757);
            this.txtCostPerUnitEdit.Name = "txtCostPerUnitEdit";
            this.txtCostPerUnitEdit.Size = new System.Drawing.Size(333, 28);
            this.txtCostPerUnitEdit.TabIndex = 31;
            this.txtCostPerUnitEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtStockEdit
            // 
            this.txtStockEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStockEdit.Location = new System.Drawing.Point(531, 644);
            this.txtStockEdit.Name = "txtStockEdit";
            this.txtStockEdit.Size = new System.Drawing.Size(333, 28);
            this.txtStockEdit.TabIndex = 30;
            this.txtStockEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTotalCostEdit
            // 
            this.txtTotalCostEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalCostEdit.Location = new System.Drawing.Point(531, 602);
            this.txtTotalCostEdit.Name = "txtTotalCostEdit";
            this.txtTotalCostEdit.Size = new System.Drawing.Size(333, 28);
            this.txtTotalCostEdit.TabIndex = 29;
            this.txtTotalCostEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtInitialStockEdit
            // 
            this.txtInitialStockEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInitialStockEdit.Location = new System.Drawing.Point(531, 718);
            this.txtInitialStockEdit.Name = "txtInitialStockEdit";
            this.txtInitialStockEdit.Size = new System.Drawing.Size(333, 28);
            this.txtInitialStockEdit.TabIndex = 28;
            this.txtInitialStockEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPriceEdit
            // 
            this.txtPriceEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPriceEdit.Location = new System.Drawing.Point(529, 482);
            this.txtPriceEdit.Name = "txtPriceEdit";
            this.txtPriceEdit.Size = new System.Drawing.Size(333, 28);
            this.txtPriceEdit.TabIndex = 26;
            this.txtPriceEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtQuantityEdit
            // 
            this.txtQuantityEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantityEdit.Location = new System.Drawing.Point(531, 527);
            this.txtQuantityEdit.Name = "txtQuantityEdit";
            this.txtQuantityEdit.Size = new System.Drawing.Size(333, 28);
            this.txtQuantityEdit.TabIndex = 25;
            this.txtQuantityEdit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtDescriptionEdit
            // 
            this.txtDescriptionEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescriptionEdit.Location = new System.Drawing.Point(533, 208);
            this.txtDescriptionEdit.Multiline = true;
            this.txtDescriptionEdit.Name = "txtDescriptionEdit";
            this.txtDescriptionEdit.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescriptionEdit.Size = new System.Drawing.Size(331, 111);
            this.txtDescriptionEdit.TabIndex = 24;
            // 
            // txtBrandEdit
            // 
            this.txtBrandEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrandEdit.Location = new System.Drawing.Point(531, 565);
            this.txtBrandEdit.Name = "txtBrandEdit";
            this.txtBrandEdit.Size = new System.Drawing.Size(333, 28);
            this.txtBrandEdit.TabIndex = 23;
            // 
            // cmbCategoryEdit
            // 
            this.cmbCategoryEdit.FormattingEnabled = true;
            this.cmbCategoryEdit.Items.AddRange(new object[] {
            "ข้าวบรรจุภัณฑ์",
            "ชุดเมล็ดข้าวปลูก",
            "ผลิตภัณฑ์ที่ทำจากข้าว"});
            this.cmbCategoryEdit.Location = new System.Drawing.Point(535, 124);
            this.cmbCategoryEdit.Name = "cmbCategoryEdit";
            this.cmbCategoryEdit.Size = new System.Drawing.Size(331, 28);
            this.cmbCategoryEdit.TabIndex = 22;
            // 
            // txtNameEdit
            // 
            this.txtNameEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameEdit.Location = new System.Drawing.Point(533, 82);
            this.txtNameEdit.Name = "txtNameEdit";
            this.txtNameEdit.Size = new System.Drawing.Size(331, 28);
            this.txtNameEdit.TabIndex = 21;
            // 
            // txtProductIdDisplay
            // 
            this.txtProductIdDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductIdDisplay.Location = new System.Drawing.Point(533, 48);
            this.txtProductIdDisplay.Name = "txtProductIdDisplay";
            this.txtProductIdDisplay.ReadOnly = true;
            this.txtProductIdDisplay.Size = new System.Drawing.Size(331, 28);
            this.txtProductIdDisplay.TabIndex = 20;
            // 
            // btnDeleteProduct
            // 
            this.btnDeleteProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnDeleteProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnDeleteProduct.Location = new System.Drawing.Point(532, 896);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(121, 51);
            this.btnDeleteProduct.TabIndex = 19;
            this.btnDeleteProduct.Text = "ลบสินค้า";
            this.btnDeleteProduct.UseVisualStyleBackColor = false;
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            // 
            // btnUpdateProduct
            // 
            this.btnUpdateProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnUpdateProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnUpdateProduct.Location = new System.Drawing.Point(401, 896);
            this.btnUpdateProduct.Name = "btnUpdateProduct";
            this.btnUpdateProduct.Size = new System.Drawing.Size(121, 51);
            this.btnUpdateProduct.TabIndex = 18;
            this.btnUpdateProduct.Text = "แก้ไข";
            this.btnUpdateProduct.UseVisualStyleBackColor = false;
            this.btnUpdateProduct.Click += new System.EventHandler(this.btnUpdateProduct_Click_1);
            // 
            // lblCurrentEditTime
            // 
            this.lblCurrentEditTime.AutoSize = true;
            this.lblCurrentEditTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentEditTime.Location = new System.Drawing.Point(394, 411);
            this.lblCurrentEditTime.Name = "lblCurrentEditTime";
            this.lblCurrentEditTime.Size = new System.Drawing.Size(100, 27);
            this.lblCurrentEditTime.TabIndex = 16;
            this.lblCurrentEditTime.Text = "แก้ไขล่าสุด :";
            // 
            // lblProductDateAdded
            // 
            this.lblProductDateAdded.AutoSize = true;
            this.lblProductDateAdded.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductDateAdded.Location = new System.Drawing.Point(393, 371);
            this.lblProductDateAdded.Name = "lblProductDateAdded";
            this.lblProductDateAdded.Size = new System.Drawing.Size(122, 27);
            this.lblProductDateAdded.TabIndex = 15;
            this.lblProductDateAdded.Text = "วันที่เพิ่มสินค้า :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(391, 331);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(103, 27);
            this.label15.TabIndex = 14;
            this.label15.Text = "วันหมดอายุ :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(393, 759);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 27);
            this.label14.TabIndex = 13;
            this.label14.Text = "จำนวนเริ่ม :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(393, 643);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(113, 27);
            this.label13.TabIndex = 12;
            this.label13.Text = "จำนวนตล็อก :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(393, 602);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 27);
            this.label12.TabIndex = 11;
            this.label12.Text = "ต้นทุนสินค้า :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(393, 718);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(116, 27);
            this.label11.TabIndex = 10;
            this.label11.Text = "ราคาทุน/กิโล :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(407, 684);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 27);
            this.label10.TabIndex = 9;
            this.label10.Text = "หน่วยนับ :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(393, 527);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(138, 27);
            this.label9.TabIndex = 8;
            this.label9.Text = "น้ำหนัก/ปริมาณ :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(389, 483);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 27);
            this.label8.TabIndex = 7;
            this.label8.Text = "ราคา :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(393, 206);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 27);
            this.label7.TabIndex = 6;
            this.label7.Text = "รายละเอียด :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(393, 565);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 27);
            this.label6.TabIndex = 5;
            this.label6.Text = "ยี่ห้อ/แบรน :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(395, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 27);
            this.label5.TabIndex = 4;
            this.label5.Text = "หมวดหมู่ :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(393, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 27);
            this.label4.TabIndex = 3;
            this.label4.Text = "ชื่อสินค้า :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(393, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 27);
            this.label3.TabIndex = 2;
            this.label3.Text = "รหัสสินค้า :";
            // 
            // pbImageEdit
            // 
            this.pbImageEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.pbImageEdit.Location = new System.Drawing.Point(21, 42);
            this.pbImageEdit.Name = "pbImageEdit";
            this.pbImageEdit.Size = new System.Drawing.Size(329, 436);
            this.pbImageEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImageEdit.TabIndex = 0;
            this.pbImageEdit.TabStop = false;
            // 
            // dgvProductList
            // 
            this.dgvProductList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.dgvProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductList.ColumnHeadersVisible = false;
            this.dgvProductList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductList.Location = new System.Drawing.Point(937, 86);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.RowHeadersVisible = false;
            this.dgvProductList.RowHeadersWidth = 62;
            this.dgvProductList.RowTemplate.Height = 28;
            this.dgvProductList.Size = new System.Drawing.Size(758, 968);
            this.dgvProductList.TabIndex = 30;
            this.dgvProductList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellClick);
            // 
            // Form_ProductList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1698, 1057);
            this.Controls.Add(this.tblMainLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_ProductList";
            this.Text = "Form_ProductList";
            this.tblMainLayout.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMainLayout;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cmbUnitMeasureEdit;
        private System.Windows.Forms.DateTimePicker dtpLastUpdatedEdit;
        private System.Windows.Forms.DateTimePicker dtpDateAddedEdit;
        private System.Windows.Forms.DateTimePicker dtpExpiryEdit;
        private System.Windows.Forms.TextBox txtStockEdit;
        private System.Windows.Forms.TextBox txtTotalCostEdit;
        private System.Windows.Forms.TextBox txtInitialStockEdit;
        private System.Windows.Forms.TextBox txtPriceEdit;
        private System.Windows.Forms.TextBox txtQuantityEdit;
        private System.Windows.Forms.TextBox txtDescriptionEdit;
        private System.Windows.Forms.TextBox txtBrandEdit;
        private System.Windows.Forms.ComboBox cmbCategoryEdit;
        private System.Windows.Forms.TextBox txtNameEdit;
        private System.Windows.Forms.TextBox txtProductIdDisplay;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnUpdateProduct;
        private System.Windows.Forms.Label lblCurrentEditTime;
        private System.Windows.Forms.Label lblProductDateAdded;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pbImageEdit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxtype;
        private RoundedTextBox txtSearchQuery;
        private System.Windows.Forms.ComboBox cmbCategoryFilter;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.DataGridView dgvProductList;
        private System.Windows.Forms.Button btnChangeImage;
        private System.Windows.Forms.TextBox txtCostPerUnitEdit;
        private System.Windows.Forms.Button btnClearForm;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
    }
}