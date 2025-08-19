using System.ComponentModel.DataAnnotations;

public class Exclusive_offer
{
    [Key]
    public int OfferID { get; set; }

    public int BenefitID { get; set; }

    public int? InternetOffered { get; set; }

    public int? SMSOffered { get; set; }

    public int? MinutesOffered { get; set; }
}

