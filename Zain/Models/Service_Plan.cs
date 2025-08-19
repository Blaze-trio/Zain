using System.ComponentModel.DataAnnotations;

public class Service_Plan
{
    [Key]
    public int PlanID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [Required]
    public int Price { get; set; }

    [Required]
    public int SMS_Offered { get; set; }

    [Required]
    public int Minutes_Offered { get; set; }

    [Required]
    public int Data_Offered { get; set; }

    [MaxLength(50)]
    public string? Description { get; set; }
}
