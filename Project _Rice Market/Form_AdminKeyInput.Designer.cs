namespace Project__Rice_Market
{
    partial class Form_AdminKeyInput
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_AdminKeyInput));
            this.btnSubmitKey = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtAdminKey = new Project__Rice_Market.RoundedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSubmitKey
            // 
            this.btnSubmitKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnSubmitKey.Location = new System.Drawing.Point(243, 285);
            this.btnSubmitKey.Name = "btnSubmitKey";
            this.btnSubmitKey.Size = new System.Drawing.Size(117, 40);
            this.btnSubmitKey.TabIndex = 2;
            this.btnSubmitKey.Text = "ตกลง";
            this.btnSubmitKey.UseVisualStyleBackColor = false;
            this.btnSubmitKey.Click += new System.EventHandler(this.btnSubmitKey_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.btnCancel.Location = new System.Drawing.Point(379, 285);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(117, 40);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "ยกเลิก";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-25, -13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(835, 475);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtAdminKey
            // 
            this.txtAdminKey.BorderColor = System.Drawing.Color.LightGray;
            this.txtAdminKey.BorderRadius = 10;
            this.txtAdminKey.BorderSize = 1;
            this.txtAdminKey.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdminKey.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdminKey.Location = new System.Drawing.Point(204, 196);
            this.txtAdminKey.Multiline = true;
            this.txtAdminKey.Name = "txtAdminKey";
            this.txtAdminKey.PasswordChar = '*';
            this.txtAdminKey.Size = new System.Drawing.Size(332, 59);
            this.txtAdminKey.TabIndex = 51;
            // 
            // Form_AdminKeyInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtAdminKey);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmitKey);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form_AdminKeyInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_AdminKeyInput";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSubmitKey;
        private System.Windows.Forms.Button btnCancel;
        private RoundedTextBox txtAdminKey;
    }
}