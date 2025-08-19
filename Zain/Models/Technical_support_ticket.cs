using System.ComponentModel.DataAnnotations;

public class Technical_support_ticket
{
    [Key]
    public int TicketID { get; set; }

    public string MobileNo { get; set; }

    [MaxLength(50)]
    public string? IssueDescription { get; set; }

    public int PriorityLevel { get; set; }

    [MaxLength(50)]
    public string Status { get; set; }
}
