using System.ComponentModel.DataAnnotations;

public class Plan_Usage
{
    [Key]
    public int UsageID { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public int? DataConsumption { get; set; }

    public int? MinutesUsed { get; set; }

    public int? SMSSent { get; set; }

    public string MobileNo { get; set; }

    public int PlanID { get; set; }
}

