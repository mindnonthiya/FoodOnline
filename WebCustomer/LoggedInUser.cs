using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebCustomer
{
    public static class LoggedInUser
    {
        public static int CustomerID { get; set; } = 0;  // ค่าเริ่มต้น = 0 (ยังไม่มีใครล็อกอิน)
        public static string CustomerName { get; set; } = "";  // เก็บชื่อผู้ใช้
    }
}

