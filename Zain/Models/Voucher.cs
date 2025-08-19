using System.ComponentModel.DataAnnotations;

public class Voucher
{
    [Key]
    public int VoucherID { get; set; }

    public int Value { get; set; }

    public DateTime ExpiryDate { get; set; }

    public int Points { get; set; }

    public string MobileNo { get; set; }

    public DateTime? RedeemDate { get; set; }

    public int ShopID { get; set; }
}
