using EcomEx.Shared.Domain.Entity;

namespace EcomEx.Domain.Products;

public class Product : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public string Sku { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid CategoryId { get; private set; }

    public Product(
        string name,
        string description,
        decimal price,
        int stockQuantity,
        string sku,
        Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.", nameof(price));

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        Sku = sku;
        CategoryId = categoryId;
        IsActive = true;
    }

    public void UpdateDetails(string newName, string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New name cannot be empty.", nameof(newName));

        Name = newName;
        Description = newDescription;
        SetLastModified();
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        StockQuantity += quantity;
        SetLastModified();
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        if (StockQuantity < quantity)
            throw new InvalidOperationException("Insufficient stock. Cannot decrease stock below zero.");

        StockQuantity -= quantity;
        SetLastModified();
    }
}