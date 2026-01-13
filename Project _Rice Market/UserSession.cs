using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project__Rice_Market
{
    // ต้องเป็น static class ปกติแบบนี้ (ห้ามมี partial และห้ามสืบทอดจาก Form)
    public static class UserSession
    {
        public static string UserName { get; set; }
    }
}