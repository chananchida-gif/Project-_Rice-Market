namespace Project__Rice_Market
{
    partial class Page_Consume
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Page_Consume));
            this.menuTimer = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1_Menu = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ImportRice = new System.Windows.Forms.ComboBox();
            this.LocalRice = new System.Windows.Forms.ComboBox();
            this.ConsumeProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1_Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.panel1_Menu, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ConsumeProducts, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(50, 180, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1397, 763);
            this.tableLayoutPanel1.TabIndex = 21;
            // 
            // panel1_Menu
            // 
            this.panel1_Menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.panel1_Menu.Controls.Add(this.label2);
            this.panel1_Menu.Controls.Add(this.label1);
            this.panel1_Menu.Controls.Add(this.ImportRice);
            this.panel1_Menu.Controls.Add(this.LocalRice);
            this.panel1_Menu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1_Menu.Location = new System.Drawing.Point(3, 3);
            this.panel1_Menu.Name = "panel1_Menu";
            this.panel1_Menu.Size = new System.Drawing.Size(144, 757);
            this.panel1_Menu.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "ข้าวนำเข้า";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "ข้าวในประเทศ";
            // 
            // ImportRice
            // 
            this.ImportRice.FormattingEnabled = true;
            this.ImportRice.Items.AddRange(new object[] {
            "ยุโรป",
            "เอเชียตะวันออก",
            "เอเชียใต้",
            "ตะวันออกเฉียงใต้"});
            this.ImportRice.Location = new System.Drawing.Point(10, 164);
            this.ImportRice.Name = "ImportRice";
            this.ImportRice.Size = new System.Drawing.Size(121, 28);
            this.ImportRice.TabIndex = 1;
            this.ImportRice.SelectedIndexChanged += new System.EventHandler(this.ImportRice_SelectedIndexChanged);
            // 
            // LocalRice
            // 
            this.LocalRice.FormattingEnabled = true;
            this.LocalRice.Items.AddRange(new object[] {
            "ข้าวเจ้า",
            "ข้าวเหนียว",
            "ข้าวไม่ขัดสี"});
            this.LocalRice.Location = new System.Drawing.Point(10, 55);
            this.LocalRice.Name = "LocalRice";
            this.LocalRice.Size = new System.Drawing.Size(122, 28);
            this.LocalRice.TabIndex = 0;
            this.LocalRice.SelectedIndexChanged += new System.EventHandler(this.LocalRice_SelectedIndexChanged);
            // 
            // ConsumeProducts
            // 
            this.ConsumeProducts.AutoScroll = true;
            this.ConsumeProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.ConsumeProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConsumeProducts.Location = new System.Drawing.Point(153, 3);
            this.ConsumeProducts.Name = "ConsumeProducts";
            this.ConsumeProducts.Size = new System.Drawing.Size(1221, 757);
            this.ConsumeProducts.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1397, 763);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Page_Consume
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1397, 763);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Page_Consume";
            this.Text = "Page_Consume";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1_Menu.ResumeLayout(false);
            this.panel1_Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer menuTimer;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1_Menu;
        private System.Windows.Forms.ComboBox ImportRice;
        private System.Windows.Forms.ComboBox LocalRice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel ConsumeProducts;
    }
}