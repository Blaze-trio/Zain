
using System.ComponentModel.DataAnnotations;

namespace Zain.Models
{
    public class customer_profile
    {
        [Key] // Primary key(nationalID, first_name, last_name, email, address, date_of_birth)
        public int nationalID { get; set; }

        [Required] // Cannot be null
        [MaxLength(50)] // Matches varchar(50) in the database
        public string first_name { get; set; } = string.Empty;

        [Required] // Cannot be null
        [MaxLength(50)] // Matches varchar(50) in the database
        public string last_name { get; set; } = string.Empty;

        [MaxLength(50)] // Matches varchar(50), optional
        public string? email { get; set; }

        [Required] // Cannot be null
        [MaxLength(70)] // Matches varchar(70)
        public string address { get; set; } = string.Empty;

        public DateTime? date_of_birth { get; set; } // Nullable
    }
}
