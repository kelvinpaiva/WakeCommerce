using WakeCommerce.Domain.Exceptions;

namespace WakeCommerce.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public int Stock { get; private set; }
    public decimal Value { get; private set; }
    public bool IsDeleted { get; private set; }

    private Product() { }

    public static Product Create(string name, int stock, decimal value)
    {
        var product = new Product();
        product.SetName(name);
        product.SetStock(stock);
        product.SetValue(value);
        product.CreatedAt = DateTime.UtcNow;
        return product;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        Name = name.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetValue(decimal value)
    {
        if (value < 0)
            throw new DomainException("Product value cannot be negative.");

        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetStock(int stock)
    {
        if (stock < 0)
            throw new DomainException("Stock cannot be negative.");

        Stock = stock;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
