using System.ComponentModel.DataAnnotations;

public class Wallet
{
    [Key]
    public int WalletID { get; set; }

    public decimal CurrentBalance { get; set; }

    [MaxLength(50)]
    public string Currency { get; set; } = "EGP";

    public DateTime? LastModifiedDate { get; set; }

    public int? NationalID { get; set; }

    public string MobileNo { get; set; }
}
