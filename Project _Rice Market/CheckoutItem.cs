using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project__Rice_Market
{
    public class CheckoutItem
    {
        public int CartItemId { get; set; }       // ID ของรายการในตะกร้า (สำหรับลบออกจากตะกร้า)
        public int ProductId { get; set; }        // ID ของสินค้า
        public string ProductName { get; set; }   // ชื่อสินค้า (สำหรับแสดงในข้อความ Error)
        public int Quantity { get; set; }         // จำนวนที่ลูกค้าต้องการสั่งซื้อ
        public decimal PriceAtOrder { get; set; } // ราคาต่อหน่วย ณ เวลาที่สั่งซื้อ (ดึงจากตาราง products)
        public int AvailableStock { get; set; }   // สต็อกคงเหลือปัจจุบัน (ดึงจากตาราง products เพื่อตรวจสอบ)
    }
}
