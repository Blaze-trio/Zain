using System.ComponentModel.DataAnnotations;

public class Subscription
{
    [Key]
    public string MobileNo { get; set; }

    [Key]
    public int PlanID { get; set; }

    public DateTime SubscriptionDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; }
}
