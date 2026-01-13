using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    public partial class Form_Chat : Form
    {
        private ricedatabase db = new ricedatabase();
        public string MyID { get; set; }
        public string TargetID { get; set; }
        private int lastMessageCount = -1;

        public Form_Chat(string currentUserName, string targetUserName)
        {
            InitializeComponent();
            this.MyID = currentUserName;
            this.TargetID = targetUserName;

            this.DoubleBuffered = true;
            panel2.AutoScroll = true;

            // ป้องกันกระพริบ
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel2, new object[] { true });

            if (MyID == "admin")
            {
                if (flowLayoutPanel1 != null) flowLayoutPanel1.AutoScroll = true;
                LoadCustomerList();
            }
        }

        private void Form_Chat_Load(object sender, EventArgs e)
        {
            LoadMessages();
            timer1.Interval = 2000;
            timer1.Start();
        }

        private void pictureSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            if (db.OpenConnection())
            {
                try
                {
                    string sql = "INSERT INTO chat_messages (sender_id, receiver_id, message_text) VALUES (@sender, @receiver, @msg)";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@sender", MyID);
                    cmd.Parameters.AddWithValue("@receiver", TargetID);
                    cmd.Parameters.AddWithValue("@msg", txtMessage.Text.Trim());

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        txtMessage.Clear();
                        txtMessage.Focus();
                        db.CloseConnection(); // ปิดก่อนเพื่อรีเฟรชข้อมูล
                        LoadMessages();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error Send: " + ex.Message); }
                finally { db.CloseConnection(); }
            }
        }

        private void LoadMessages()
        {
            if (string.IsNullOrEmpty(TargetID)) return;

            if (db.OpenConnection())
            {
                try
                {
                    string sql = "SELECT * FROM chat_messages WHERE (sender_id=@me AND receiver_id=@target) " +
                                 "OR (sender_id=@target AND receiver_id=@me) ORDER BY created_at ASC";

                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@me", MyID);
                    cmd.Parameters.AddWithValue("@target", TargetID);

                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);

                    if (dt.Rows.Count != lastMessageCount)
                    {
                        panel2.Controls.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            string msg = row["message_text"].ToString();
                            bool isMe = row["sender_id"].ToString() == MyID;
                            AddBubble(msg, isMe);
                        }
                        lastMessageCount = dt.Rows.Count;
                        ScrollToBottom();
                    }
                }
                catch { }
                finally { db.CloseConnection(); }
            }
        }

        private void AddBubble(string text, bool isMe)
        {
            Panel row = new Panel();
            row.Width = panel2.Width - 35;
            row.AutoSize = true;
            row.Dock = DockStyle.Top;
            row.Padding = new Padding(10, 5, 10, 5);

            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Leelawadee UI", 11);
            lbl.Padding = new Padding(12, 8, 12, 8);
            lbl.AutoSize = true;
            lbl.MaximumSize = new Size((int)(panel2.Width * 0.75), 0);

            if (isMe)
            {
                lbl.BackColor = Color.FromArgb(172, 194, 34);
                lbl.ForeColor = Color.White;
                lbl.Location = new Point(row.Width - lbl.PreferredWidth - 20, 5);
                lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {
                lbl.BackColor = Color.White;
                lbl.ForeColor = Color.Black;
                lbl.Location = new Point(10, 5);
                lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            row.Controls.Add(lbl);
            panel2.Controls.Add(row);
            row.BringToFront();
        }

        private void ScrollToBottom()
        {
            panel2.VerticalScroll.Value = panel2.VerticalScroll.Maximum;
            panel2.PerformLayout();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            LoadMessages();
            if (MyID == "admin") LoadCustomerList();
        }

        private void LoadCustomerList()
        {
            if (flowLayoutPanel1 == null) return;
            if (db.OpenConnection())
            {
                try
                {
                    string sql = @"SELECT sender_id, SUM(CASE WHEN is_read = 0 THEN 1 ELSE 0 END) as unread_count 
                                   FROM chat_messages WHERE receiver_id = 'admin' GROUP BY sender_id";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);

                    flowLayoutPanel1.Controls.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        string customerName = row["sender_id"].ToString();
                        int unread = Convert.ToInt32(row["unread_count"]);

                        Button btn = new Button();
                        btn.Width = flowLayoutPanel1.Width - 25;
                        btn.Height = 50;
                        btn.BackColor = Color.White;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.Text = unread > 0 ? $"{customerName} ({unread})" : customerName;
                        if (unread > 0) { btn.ForeColor = Color.Red; btn.Font = new Font(btn.Font, FontStyle.Bold); }

                        btn.Click += (s, ev) => {
                            TargetID = customerName;
                            if (label1 != null) label1.Text = "กำลังคุยกับ: " + customerName;
                            UpdateMessageStatus(customerName);
                            lastMessageCount = -1;
                            LoadMessages();
                        };
                        flowLayoutPanel1.Controls.Add(btn);
                    }
                }
                finally { db.CloseConnection(); }
            }
        }

        private void UpdateMessageStatus(string senderName)
        {
            if (db.OpenConnection())
            {
                try
                {
                    string sql = "UPDATE chat_messages SET is_read = 1 WHERE sender_id = @sender AND receiver_id = 'admin' AND is_read = 0";
                    MySqlCommand cmd = new MySqlCommand(sql, db.GetConnection());
                    cmd.Parameters.AddWithValue("@sender", senderName);
                    cmd.ExecuteNonQuery();
                }
                finally { db.CloseConnection(); }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}