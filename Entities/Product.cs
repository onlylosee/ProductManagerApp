using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagerApp.Entities;

[Table("PRODUCT")]
public class Product
{
    [Key]
    [Column("PRODUCT_ARTICLE")]
    [MaxLength(7)]
    public string ProductArticle { get; set; } = string.Empty;

    [Column("PRODUCT_NAME")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Column("DESCRIPTION")]
    public string? Description { get; set; }

    [Column("MANUFACTURER")]
    [MaxLength(100)]
    public string? Manufacturer { get; set; }

    [Column("SUPPLIER")]
    [Required]
    [MaxLength(100)]
    public string Supplier { get; set; } = string.Empty;

    [Column("PRICE")]
    [Required]
    public decimal Price { get; set; }

    [Column("UNIT")]
    [Required]
    [MaxLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Column("STOCK_QUANTITY")]
    [Required]
    public int StockQuantity { get; set; }
}
