namespace Project__Rice_Market
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.bolf1 = new System.Windows.Forms.Button();
            this.pi1 = new System.Windows.Forms.PictureBox();
            this.bolf2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pi1)).BeginInit();
            this.SuspendLayout();
            // 
            // bolf1
            // 
            this.bolf1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(108)))), ((int)(((byte)(34)))));
            this.bolf1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bolf1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bolf1.ForeColor = System.Drawing.Color.White;
            this.bolf1.Location = new System.Drawing.Point(205, 329);
            this.bolf1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bolf1.Name = "bolf1";
            this.bolf1.Size = new System.Drawing.Size(279, 46);
            this.bolf1.TabIndex = 1;
            this.bolf1.Text = "I have an account";
            this.bolf1.UseVisualStyleBackColor = false;
            this.bolf1.Click += new System.EventHandler(this.bolf1_Click);
            // 
            // pi1
            // 
            this.pi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pi1.Image = ((System.Drawing.Image)(resources.GetObject("pi1.Image")));
            this.pi1.Location = new System.Drawing.Point(0, 0);
            this.pi1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pi1.Name = "pi1";
            this.pi1.Size = new System.Drawing.Size(980, 533);
            this.pi1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pi1.TabIndex = 0;
            this.pi1.TabStop = false;
            // 
            // bolf2
            // 
            this.bolf2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bolf2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bolf2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(108)))), ((int)(((byte)(34)))));
            this.bolf2.Location = new System.Drawing.Point(533, 330);
            this.bolf2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bolf2.Name = "bolf2";
            this.bolf2.Size = new System.Drawing.Size(279, 46);
            this.bolf2.TabIndex = 2;
            this.bolf2.Text = "Create an account";
            this.bolf2.UseVisualStyleBackColor = true;
            this.bolf2.Click += new System.EventHandler(this.bolf2_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 533);
            this.Controls.Add(this.bolf2);
            this.Controls.Add(this.bolf1);
            this.Controls.Add(this.pi1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoginForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pi1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pi1;
        private System.Windows.Forms.Button bolf1;
        private System.Windows.Forms.Button bolf2;
    }
}

