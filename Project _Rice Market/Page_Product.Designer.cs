namespace Project__Rice_Market
{
    partial class Page_Product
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.PlantProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1_Filter = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.PlantFilter = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1_Filter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(202)))), ((int)(((byte)(127)))));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.PlantProducts, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1_Filter, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(50, 180, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1397, 763);
            this.tableLayoutPanel1.TabIndex = 35;
            // 
            // PlantProducts
            // 
            this.PlantProducts.AutoScroll = true;
            this.PlantProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PlantProducts.Location = new System.Drawing.Point(153, 3);
            this.PlantProducts.Name = "PlantProducts";
            this.PlantProducts.Size = new System.Drawing.Size(1241, 757);
            this.PlantProducts.TabIndex = 1;
            // 
            // panel1_Filter
            // 
            this.panel1_Filter.Controls.Add(this.label1);
            this.panel1_Filter.Controls.Add(this.PlantFilter);
            this.panel1_Filter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1_Filter.Location = new System.Drawing.Point(3, 3);
            this.panel1_Filter.Name = "panel1_Filter";
            this.panel1_Filter.Size = new System.Drawing.Size(144, 757);
            this.panel1_Filter.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "ผลิตภัณฑ์จากข้าว";
            // 
            // PlantFilter
            // 
            this.PlantFilter.FormattingEnabled = true;
            this.PlantFilter.Items.AddRange(new object[] {
            "ทั้งหมด",
            "ผลิตภัณพ์สุขภาพจากข้าว",
            "ข้าวแปรรูป",
            "สินค้าเพื่อความงาม",
            "อาหารสัตว์และปุ๋ย"});
            this.PlantFilter.Location = new System.Drawing.Point(10, 49);
            this.PlantFilter.Name = "PlantFilter";
            this.PlantFilter.Size = new System.Drawing.Size(122, 28);
            this.PlantFilter.TabIndex = 0;
            this.PlantFilter.SelectedIndexChanged += new System.EventHandler(this.PlantFilter_SelectedIndexChanged);
            // 
            // Page_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1397, 763);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Page_Product";
            this.Text = "Page_Product";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1_Filter.ResumeLayout(false);
            this.panel1_Filter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1_Filter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox PlantFilter;
        private System.Windows.Forms.FlowLayoutPanel PlantProducts;
    }
}