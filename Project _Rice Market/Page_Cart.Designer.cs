namespace Project__Rice_Market
{
    partial class Page_Cart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Page_Cart));
            this.panelSearch = new System.Windows.Forms.Panel();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblTotalPrice = new Project__Rice_Market.RoundedTextBox();
            this.lblPriceText = new System.Windows.Forms.Label();
            this.lblBuyAmountText = new System.Windows.Forms.Label();
            this.txtBuyAmount = new Project__Rice_Market.RoundedTextBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.txtSearchCart = new Project__Rice_Market.RoundedTextBox();
            this.cbSelectAll = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanelCartItems = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSearch
            // 
            this.panelSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.panelSearch.Controls.Add(this.btnCheckout);
            this.panelSearch.Controls.Add(this.lblTotalPrice);
            this.panelSearch.Controls.Add(this.lblPriceText);
            this.panelSearch.Controls.Add(this.lblBuyAmountText);
            this.panelSearch.Controls.Add(this.txtBuyAmount);
            this.panelSearch.Controls.Add(this.pictureBox6);
            this.panelSearch.Controls.Add(this.txtSearchCart);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1698, 98);
            this.panelSearch.TabIndex = 0;
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.btnCheckout.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnCheckout.Location = new System.Drawing.Point(1319, 25);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(146, 58);
            this.btnCheckout.TabIndex = 30;
            this.btnCheckout.Text = "สั่งซื้อสินค้า";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.BtnCheckout_Click);
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.BorderColor = System.Drawing.Color.LightGray;
            this.lblTotalPrice.BorderRadius = 10;
            this.lblTotalPrice.BorderSize = 1;
            this.lblTotalPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblTotalPrice.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.Location = new System.Drawing.Point(1036, 42);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.ReadOnly = true;
            this.lblTotalPrice.Size = new System.Drawing.Size(255, 31);
            this.lblTotalPrice.TabIndex = 29;
            // 
            // lblPriceText
            // 
            this.lblPriceText.AutoSize = true;
            this.lblPriceText.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceText.Location = new System.Drawing.Point(872, 38);
            this.lblPriceText.Name = "lblPriceText";
            this.lblPriceText.Size = new System.Drawing.Size(132, 36);
            this.lblPriceText.TabIndex = 28;
            this.lblPriceText.Text = "ราคาทั้งหมด :";
            // 
            // lblBuyAmountText
            // 
            this.lblBuyAmountText.AutoSize = true;
            this.lblBuyAmountText.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuyAmountText.Location = new System.Drawing.Point(517, 33);
            this.lblBuyAmountText.Name = "lblBuyAmountText";
            this.lblBuyAmountText.Size = new System.Drawing.Size(135, 36);
            this.lblBuyAmountText.TabIndex = 27;
            this.lblBuyAmountText.Text = "จำนวนสินค้า :";
            // 
            // txtBuyAmount
            // 
            this.txtBuyAmount.BorderColor = System.Drawing.Color.LightGray;
            this.txtBuyAmount.BorderRadius = 10;
            this.txtBuyAmount.BorderSize = 1;
            this.txtBuyAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBuyAmount.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuyAmount.Location = new System.Drawing.Point(683, 37);
            this.txtBuyAmount.Name = "txtBuyAmount";
            this.txtBuyAmount.ReadOnly = true;
            this.txtBuyAmount.Size = new System.Drawing.Size(157, 31);
            this.txtBuyAmount.TabIndex = 26;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.White;
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(408, 33);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(31, 36);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 25;
            this.pictureBox6.TabStop = false;
            // 
            // txtSearchCart
            // 
            this.txtSearchCart.BorderColor = System.Drawing.Color.LightGray;
            this.txtSearchCart.BorderRadius = 10;
            this.txtSearchCart.BorderSize = 1;
            this.txtSearchCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchCart.Font = new System.Drawing.Font("Microsoft YaHei UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCart.Location = new System.Drawing.Point(27, 25);
            this.txtSearchCart.Name = "txtSearchCart";
            this.txtSearchCart.Size = new System.Drawing.Size(426, 51);
            this.txtSearchCart.TabIndex = 21;
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.AutoSize = true;
            this.cbSelectAll.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSelectAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.cbSelectAll.Location = new System.Drawing.Point(12, 6);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(127, 35);
            this.cbSelectAll.TabIndex = 0;
            this.cbSelectAll.Text = "เลือกทั้งหมด";
            this.cbSelectAll.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(161)))), ((int)(((byte)(2)))));
            this.panel1.Controls.Add(this.cbSelectAll);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 98);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1698, 48);
            this.panel1.TabIndex = 1;
            // 
            // flowLayoutPanelCartItems
            // 
            this.flowLayoutPanelCartItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCartItems.Location = new System.Drawing.Point(0, 146);
            this.flowLayoutPanelCartItems.Name = "flowLayoutPanelCartItems";
            this.flowLayoutPanelCartItems.Size = new System.Drawing.Size(1698, 911);
            this.flowLayoutPanelCartItems.TabIndex = 2;
            // 
            // Page_Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.ClientSize = new System.Drawing.Size(1698, 1057);
            this.Controls.Add(this.flowLayoutPanelCartItems);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Page_Cart";
            this.Text = "Page_Cart";
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Button btnCheckout;
        private RoundedTextBox lblTotalPrice;
        private System.Windows.Forms.Label lblPriceText;
        private System.Windows.Forms.Label lblBuyAmountText;
        private RoundedTextBox txtBuyAmount;
        private System.Windows.Forms.PictureBox pictureBox6;
        private RoundedTextBox txtSearchCart;
        private System.Windows.Forms.CheckBox cbSelectAll;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCartItems;
    }
}