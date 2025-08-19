using System.ComponentModel.DataAnnotations;

namespace Zain.Models // Adjust namespace to match your project
{
    public class viewallResolvedTickets
    {
        [Key]
        public int ticketID { get; set; }

        public string mobileNo { get; set; }

        [MaxLength(50)]
        public string? issue_description { get; set; }

        public int priority_level { get; set; }

        [MaxLength(50)]
        public string status { get; set; }

    }
}