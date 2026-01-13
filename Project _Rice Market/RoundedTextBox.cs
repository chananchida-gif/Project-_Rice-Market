using System;
using System.Drawing;
using System.Drawing.Drawing2D; // สำหรับ GraphicsPath
using System.Windows.Forms;

namespace Project__Rice_Market // <<-- ตรวจสอบว่าตรงกับ Namespace ของคุณ
{
    public class RoundedTextBox : TextBox
    {
        private int borderRadius = 10; // กำหนดรัศมีของขอบมน
        private Color borderColor = Color.LightGray; // สีกรอบ
        private int borderSize = 1; // ขนาดของเส้นขอบ

        // Properties ที่เราจะตั้งค่าจาก Designer
        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    this.Invalidate(); // บังคับให้ Control วาดใหม่
                }
            }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                if (value >= 0)
                {
                    borderSize = value;
                    this.Invalidate();
                }
            }
        }

        public RoundedTextBox()
        {
            this.BorderStyle = BorderStyle.None; // สำคัญ: กำหนดให้ไม่มีขอบเริ่มต้น
            // เพิ่ม Padding ด้านซ้ายเพื่อไม่ให้ข้อความชนขอบมน
            this.Padding = new Padding(borderRadius + borderSize, this.Padding.Top, this.Padding.Right, this.Padding.Bottom);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // ให้ Base class วาดส่วนอื่นๆ ของ TextBox

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // เพื่อให้เส้นขอบเรียบเนียน

            Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height); // พื้นที่ของ Control
            RectangleF borderRect = new RectangleF(bounds.X + borderSize / 2, bounds.Y + borderSize / 2, bounds.Width - borderSize, bounds.Height - borderSize);

            using (GraphicsPath path = GetRoundedRectanglePath(borderRect, borderRadius))
            using (Pen pen = new Pen(borderColor, borderSize))
            {
                // วาดเส้นขอบ
                g.DrawPath(pen, path);
            }
        }

        // เมธอดช่วยสร้างเส้นทางรูปสี่เหลี่ยมผืนผ้าที่มีขอบมน
        private GraphicsPath GetRoundedRectanglePath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            // ลด radius ลงครึ่งหนึ่งเพื่อแก้ไขปัญหาการวาดขอบชนกันเมื่อใช้ค่า radius เต็ม
            float r = radius / 2;
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        // เมธอดนี้สำคัญสำหรับการกำหนดขอบเขตการวาดของ Control
        // เพื่อให้ขอบของ TextBox เป็นขอบมนจริงๆ
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Region = new Region(GetRoundedRectanglePath(this.ClientRectangle, borderRadius));
        }
    }
}