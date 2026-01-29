using App.Domain.Common.Models;

namespace App.Domain.Products;

public sealed class Product : BaseAuditableEntity
{
    private Product()
    {
    }

    private Product(string name, float interestRate)
    {
        Name = name;
        InterestRate = interestRate;
    }

    public string Name { get; private set; } = string.Empty;
    public float InterestRate { get; private set; }

    public static Product Create(string name, float interestRate)
    {
        return new Product(name, interestRate);
    }
}
