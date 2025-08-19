using System.ComponentModel.DataAnnotations;

public class process_payment
{
    [Key]
    public int PaymentID { get; set; }

    public int PlanID { get; set; }

    public decimal RemainingAmount { get; set; }

    public decimal ExtraAmount { get; set; }
}
