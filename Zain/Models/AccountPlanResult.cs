using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zain.Models
{
    public class AccountPlanResult
    {
        public string mobileNo { get; set; } = string.Empty; // Mobile number is the primary key and cannot be null.
        public string pass { get; set; } = string.Empty; // Represents 'pass' in the table.
        public decimal balance { get; set; } // Maps to 'balance'.
        public string account_type { get; set; } = string.Empty; // Maps to 'account_type'.
        public DateTime start_date { get; set; } // Maps to 'start_date'.
        public string status { get; set; } // Maps to 'status', defaulting to "active".
        public int points { get; set; } // Maps to 'points', defaulting to 0.
        public int? nationalID { get; set; } // Maps to 'nationalID', can be null.
        public int planId { get; set; }
        public string name { get; set; }
        public int price { get; set; }
        public int SMS_offered { get; set; }
        public int minutes_offered { get; set; }
        public int data_offered { get; set; }
        public string? description { get; set; }
    }
}
