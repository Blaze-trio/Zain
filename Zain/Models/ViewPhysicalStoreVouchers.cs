using System;

namespace Zain.Models // Adjust namespace to match your project
{
    public class ViewPhysicalStoreVouchers
    {
        public int shopID { get; set; }
        public string address { get; set; }
        public string working_hours { get; set; }
        public int voucherID { get; set; }
        public int value { get; set; }
    }
}
