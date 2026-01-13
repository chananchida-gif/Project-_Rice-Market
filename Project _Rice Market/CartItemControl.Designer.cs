namespace Project__Rice_Market
{
    partial class CartItemControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartItemControl));
            this.cbSelectItem = new System.Windows.Forms.CheckBox();
            this.pbItemImage = new System.Windows.Forms.PictureBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemPrice = new System.Windows.Forms.Label();
            this.btnDecrease = new System.Windows.Forms.Button();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnIncrease = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.PictureBox();
            this.lblTotalPricePerItem = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbItemImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemove)).BeginInit();
            this.SuspendLayout();
            // 
            // cbSelectItem
            // 
            this.cbSelectItem.AutoSize = true;
            this.cbSelectItem.Location = new System.Drawing.Point(12, 15);
            this.cbSelectItem.Name = "cbSelectItem";
            this.cbSelectItem.Size = new System.Drawing.Size(22, 21);
            this.cbSelectItem.TabIndex = 0;
            this.cbSelectItem.UseVisualStyleBackColor = true;
            // 
            // pbItemImage
            // 
            this.pbItemImage.Location = new System.Drawing.Point(26, 54);
            this.pbItemImage.Name = "pbItemImage";
            this.pbItemImage.Size = new System.Drawing.Size(263, 292);
            this.pbItemImage.TabIndex = 1;
            this.pbItemImage.TabStop = false;
            this.pbItemImage.Click += new System.EventHandler(this.pbItemImage_Click);
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Location = new System.Drawing.Point(22, 349);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(34, 20);
            this.lblItemName.TabIndex = 2;
            this.lblItemName.Text = "ชื่อ :";
            // 
            // lblItemPrice
            // 
            this.lblItemPrice.AutoSize = true;
            this.lblItemPrice.Location = new System.Drawing.Point(22, 382);
            this.lblItemPrice.Name = "lblItemPrice";
            this.lblItemPrice.Size = new System.Drawing.Size(47, 20);
            this.lblItemPrice.TabIndex = 3;
            this.lblItemPrice.Text = "ราคา :";
            // 
            // btnDecrease
            // 
            this.btnDecrease.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDecrease.Location = new System.Drawing.Point(173, 439);
            this.btnDecrease.Name = "btnDecrease";
            this.btnDecrease.Size = new System.Drawing.Size(34, 37);
            this.btnDecrease.TabIndex = 4;
            this.btnDecrease.Text = "-";
            this.btnDecrease.UseVisualStyleBackColor = true;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(72, 439);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.ReadOnly = true;
            this.txtQuantity.Size = new System.Drawing.Size(95, 32);
            this.txtQuantity.TabIndex = 5;
            // 
            // btnIncrease
            // 
            this.btnIncrease.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncrease.Location = new System.Drawing.Point(213, 439);
            this.btnIncrease.Name = "btnIncrease";
            this.btnIncrease.Size = new System.Drawing.Size(34, 37);
            this.btnIncrease.TabIndex = 6;
            this.btnIncrease.Text = "+";
            this.btnIncrease.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Image = ((System.Drawing.Image)(resources.GetObject("btnRemove.Image")));
            this.btnRemove.Location = new System.Drawing.Point(280, 15);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(23, 25);
            this.btnRemove.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRemove.TabIndex = 7;
            this.btnRemove.TabStop = false;
            // 
            // lblTotalPricePerItem
            // 
            this.lblTotalPricePerItem.AutoSize = true;
            this.lblTotalPricePerItem.Location = new System.Drawing.Point(22, 414);
            this.lblTotalPricePerItem.Name = "lblTotalPricePerItem";
            this.lblTotalPricePerItem.Size = new System.Drawing.Size(71, 20);
            this.lblTotalPricePerItem.TabIndex = 8;
            this.lblTotalPricePerItem.Text = "ราคารวม :";
            // 
            // CartItemControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.Controls.Add(this.lblTotalPricePerItem);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnIncrease);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnDecrease);
            this.Controls.Add(this.lblItemPrice);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.pbItemImage);
            this.Controls.Add(this.cbSelectItem);
            this.Name = "CartItemControl";
            this.Size = new System.Drawing.Size(319, 488);
            this.Load += new System.EventHandler(this.CartItemControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbItemImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemove)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbSelectItem;
        private System.Windows.Forms.PictureBox pbItemImage;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblItemPrice;
        private System.Windows.Forms.Button btnDecrease;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnIncrease;
        private System.Windows.Forms.PictureBox btnRemove;
        private System.Windows.Forms.Label lblTotalPricePerItem;
    }
}
