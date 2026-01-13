using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project__Rice_Market
{
    public class PromotionDraftData
    {
        public int PromoId { get; set; }
        public string PromoName { get; set; }
        public string PromoCode { get; set; }
        public string DiscountValue { get; set; } // สำหรับเก็บค่าจาก txtQtyLimit
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public string QtyLimit { get; set; }      // สำหรับเก็บค่าจาก cmbCurrency
        public string ValueLimit { get; set; }    // สำหรับเก็บค่าจาก txtMaxDiscount
        public string ImagePath { get; set; }
    }
}