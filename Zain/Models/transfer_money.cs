using System.ComponentModel.DataAnnotations;

public class transfer_money
{
    [Key]
    public int TransferID { get; set; }

    public int WalletID1 { get; set; }

    public int WalletID2 { get; set; }

    public decimal Amount { get; set; }

    public DateTime TransferDate { get; set; }
}
