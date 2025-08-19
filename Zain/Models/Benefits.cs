using System.ComponentModel.DataAnnotations;

public class Benefits
{
    [Key]
    public int BenefitID { get; set; }

    [MaxLength(50)]
    public string? Description { get; set; }

    public DateTime? ValidityDate { get; set; }

    [MaxLength(50)]
    public string Status { get; set; }

    public string MobileNo { get; set; }
}
