using System.ComponentModel.DataAnnotations;
namespace Zain.Models
{
    public class AllCustomerAccount
    {
        [Key]
        public string mobileNo { get; set; }
        public string account_type { get; set; }
        public string status { get; set; }
        public DateTime start_date { get; set; }
        public decimal balance { get; set; }
        public int points { get; set; }

        // Any other properties from the customer_profile table if necessary
        public int nationalID { get; set; }
        public string first_name { get; set; } // For example, assuming the customer_profile table has these fields
        public string last_name { get; set; }
        // Add other fields as per your `customer_profile` table columns
    }
}
//(mobileNo, pass, balance, account_type, start_date, status, points, nationalID)