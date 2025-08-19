using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zain.Models
{
    public class customer_account
    {
        [Key]
        [Column(TypeName = "char(11)")]
        public string mobileNo { get; set; } = string.Empty; // Mobile number is the primary key and cannot be null.

        [Required]
        [MaxLength(50)]
        public string pass { get; set; } = string.Empty; // Represents 'pass' in the table.

        [Column(TypeName = "decimal(10,1)")]
        public decimal balance { get; set; } // Maps to 'balance'.

        [Required]
        [MaxLength(50)]
        public string account_type { get; set; } = string.Empty; // Maps to 'account_type'.

        [Required]
        public DateTime start_date { get; set; } // Maps to 'start_date'.

        [MaxLength(50)]
        public string status { get; set; } = "active"; // Maps to 'status', defaulting to "active".

        public int points { get; set; } = 0; // Maps to 'points', defaulting to 0.

        public int? nationalID { get; set; } // Maps to 'nationalID', can be null.

        [ForeignKey("NationalID")]
        public customer_profile? CustomerProfile { get; set; } // Navigation property for the foreign key.

    }

}
