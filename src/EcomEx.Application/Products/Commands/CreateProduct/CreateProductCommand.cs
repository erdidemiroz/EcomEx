using MediatR;
using System.ComponentModel.DataAnnotations;

namespace EcomEx.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string Sku,
    Guid CategoryId)
    : IRequest<Guid>
{
    [Required(ErrorMessage = "Ürün Adı zorunludur.")]
    [MaxLength(100)]
    public string Name { get; set; } = Name;

    [MaxLength(500)]
    public string Description { get; set; } = Description;

    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat pozitif bir değer olmalıdır.")]
    public decimal Price { get; set; } = Price;

    [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı negatif olamaz.")]
    public int StockQuantity { get; set; } = StockQuantity;

    [Required(ErrorMessage = "SKU zorunludur.")]
    public string Sku { get; set; } = Sku;

    [Required(ErrorMessage = "Kategori ID zorunludur.")]
    public Guid CategoryId { get; set; } = CategoryId;
}