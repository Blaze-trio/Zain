using System.ComponentModel.DataAnnotations;

public class Payment
{
    [Key]
    public int PaymentID { get; set; }

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public DateTime DateOfPayment { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; }

    public string MobileNo { get; set; }
}
