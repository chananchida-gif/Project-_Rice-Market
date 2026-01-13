using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project__Rice_Market
{
    public partial class Form_AdminKeyInput : Form
    {
        
        private const string ADMIN_KEY = "663050";
       
        public bool IsKeyValid { get; private set; } = false;

        public Form_AdminKeyInput()
        {
            InitializeComponent();

            
            this.Text = "รหัสผู้ดูแลระบบ";
            this.FormBorderStyle = FormBorderStyle.FixedDialog; 
            this.MaximizeBox = false; 
            this.MinimizeBox = false; 
            this.StartPosition = FormStartPosition.CenterParent;

            // ผูก Event Enter/KeyPress เพื่อให้กด Enter ได้
            txtAdminKey.KeyPress += new KeyPressEventHandler(txtAdminKey_KeyPress);
        }
        
        private void PerformKeyValidation()
        {
            string inputKey = txtAdminKey.Text.Trim();

            if (inputKey == ADMIN_KEY)
            {
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                
                MessageBox.Show("รหัสคีย์ผู้ดูแลระบบไม่ถูกต้อง กรุณาลองใหม่อีกครั้ง", "Login ล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminKey.Clear();
                txtAdminKey.Focus();
            }
        }
        private void btnSubmitKey_Click(object sender, EventArgs e)
        {
            PerformKeyValidation();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void txtAdminKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; 
                PerformKeyValidation();
            }
        }

        private void txtAdminKey_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void ValidateAndClose()
        {
            string inputKey = txtAdminKey.Text.Trim();

            if (inputKey == ADMIN_KEY)
            {
                this.IsKeyValid = true;
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            else
            {
                MessageBox.Show("รหัสคีย์ผู้ดูแลระบบไม่ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAdminKey.Clear();
                txtAdminKey.Focus();
                this.IsKeyValid = false; 
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}