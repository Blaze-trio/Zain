using System.ComponentModel.DataAnnotations;

public class Points_group
{
    [Key]
    public int PointID { get; set; }

    public int BenefitID { get; set; }

    public int PointsAmount { get; set; }

    public int PaymentID { get; set; }
}
