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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void bolf1_Click(object sender, EventArgs e)
        {
            // สร้างอินสแตนซ์ของ LoginForm1
            login_form1 form1 = new login_form1();

            // แสดงฟอร์มใหม่
            form1.Show();

            // ปิดฟอร์มปัจจุบัน ถ้าต้องการ
            this.Hide();
        }

        private void bolf2_Click(object sender, EventArgs e) // ปุ่มไปหน้าสมัครสมาชิก
        {
            login_form2 form2 = new login_form2();

            this.Hide(); // ซ่อนหน้าหลักไปก่อน

            // เปิดหน้าสมัครสมาชิก และรอฟังผลลัพธ์
            DialogResult result = form2.ShowDialog();

            // ⭐️ เช็คผลลัพธ์ตอนหน้า form2 ปิดลง ⭐️
            if (result == DialogResult.OK)
            {
                // กรณี: สมัครสำเร็จ (OK) -> ไปหน้า Login ต่อเลย
                login_form1 loginPage = new login_form1();
                loginPage.Show();
                // this.Close(); // ถ้าอยากปิดหน้าหลักทิ้งไปเลยให้เปิดบรรทัดนี้
            }
            else
            {
                // กรณี: กดย้อนกลับ หรือปิดหน้าต่างเฉยๆ (Cancel) -> กลับมาโชว์หน้าหลักเหมือนเดิม
                this.Show();
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // ถ้าผู้ใช้กด X ให้ปิดโปรแกรมทิ้งทั้งหมดเลย
                Application.Exit();
            }
        }
    }
}
