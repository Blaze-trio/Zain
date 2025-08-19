using System.ComponentModel.DataAnnotations;

public class Shop
{
    [Key]
    public int shopID { get; set; }

    [MaxLength(50)]
    public string? name { get; set; }

    [MaxLength(50)]
    public string? Category { get; set; }
}
