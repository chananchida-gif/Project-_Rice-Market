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
        // กำหนด Admin Key ที่ถูกต้อง
        private const string ADMIN_KEY = "663050";
        // Property เพื่อแจ้งผลลัพธ์กลับไปยัง Form Login
        public bool IsKeyValid { get; private set; } = false;

        public Form_AdminKeyInput()
        {
            InitializeComponent();

            // ตั้งค่าเริ่มต้นของ Form เพื่อให้ดูเป็น Dialog
            this.Text = "รหัสผู้ดูแลระบบ";
            this.FormBorderStyle = FormBorderStyle.FixedDialog; // ปรับขนาดไม่ได้
            this.MaximizeBox = false; // ปิดปุ่ม Maximize
            this.MinimizeBox = false; // ปิดปุ่ม Minimize
            this.StartPosition = FormStartPosition.CenterParent; // ให้แสดงอยู่ตรงกลาง Form Login

            // ผูก Event Enter/KeyPress เพื่อให้กด Enter ได้
            txtAdminKey.KeyPress += new KeyPressEventHandler(txtAdminKey_KeyPress);
        }
        // ⭐️ 2. Logic ตรวจสอบคีย์และเปลี่ยนหน้า ⭐️
        private void PerformKeyValidation()
        {
            string inputKey = txtAdminKey.Text.Trim();

            if (inputKey == ADMIN_KEY)
            {
                // ✅ รหัสถูกต้อง:
                // 1. ไม่ต้องเปิด Dashboard ที่นี่ (เดี๋ยวให้หน้า Login เปิดเอง)
                // 2. ส่งค่า OK กลับไปบอกหน้า Login
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // ❌ รหัสผิด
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
            // ตั้งค่าผลลัพธ์เป็น Cancel และปิด Form
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void txtAdminKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // ป้องกันเสียง "ติ๊ง" (ถ้ามี)
                PerformKeyValidation();
            }
        }

        private void txtAdminKey_TextChanged(object sender, EventArgs e)
        {
            // Event นี้ว่างไว้ตามโครงสร้างเดิม
        }
        private void ValidateAndClose()
        {
            string inputKey = txtAdminKey.Text.Trim();

            if (inputKey == ADMIN_KEY)
            {
                this.IsKeyValid = true;
                this.DialogResult = DialogResult.OK; // ส่งสถานะ "OK" กลับไป
                this.Close();
            }
            else
            {
                MessageBox.Show("รหัสคีย์ผู้ดูแลระบบไม่ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAdminKey.Clear();
                txtAdminKey.Focus();
                this.IsKeyValid = false; // รหัสไม่ถูกต้อง, Property นี้ยังคงเป็น False
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}