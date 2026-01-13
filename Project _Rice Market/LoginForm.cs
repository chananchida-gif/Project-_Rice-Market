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
            
            login_form1 form1 = new login_form1();

           
            form1.Show();

            
            this.Hide();
        }

        private void bolf2_Click(object sender, EventArgs e) 
        {
            login_form2 form2 = new login_form2();

            this.Hide(); 

            // เปิดหน้าสมัครสมาชิก และรอฟังผลลัพธ์
            DialogResult result = form2.ShowDialog();

            
            if (result == DialogResult.OK)
            {
                
                login_form1 loginPage = new login_form1();
                loginPage.Show();
                
            }
            else
            {
                
                this.Show();
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                
                Application.Exit();
            }
        }
    }
}
