using FluentAssertions;
using WakeCommerce.Domain.Entities;
using WakeCommerce.Domain.Exceptions;

namespace WakeCommerce.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        product.Name.Should().Be("Test Product");
        product.Stock.Should().Be(10);
        product.Value.Should().Be(99.90m);
        product.IsDeleted.Should().BeFalse();
        product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithNegativeValue_ShouldThrowDomainException()
    {
        var act = () => Product.Create("Test Product", 10, -1m);

        act.Should().Throw<DomainException>()
            .WithMessage("Product value cannot be negative.");
    }

    [Fact]
    public void Create_WithNegativeStock_ShouldThrowDomainException()
    {
        var act = () => Product.Create("Test Product", -1, 99.90m);

        act.Should().Throw<DomainException>()
            .WithMessage("Stock cannot be negative.");
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        var act = () => Product.Create("", 10, 99.90m);

        act.Should().Throw<DomainException>()
            .WithMessage("Product name cannot be empty.");
    }

    [Fact]
    public void SetValue_WithNegativeValue_ShouldThrowDomainException()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        var act = () => product.SetValue(-5m);

        act.Should().Throw<DomainException>()
            .WithMessage("Product value cannot be negative.");
    }

    [Fact]
    public void SetValue_WithZero_ShouldSucceed()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        product.SetValue(0m);

        product.Value.Should().Be(0m);
    }

    [Fact]
    public void SetStock_WithNegativeStock_ShouldThrowDomainException()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        var act = () => product.SetStock(-1);

        act.Should().Throw<DomainException>()
            .WithMessage("Stock cannot be negative.");
    }

    [Fact]
    public void SetName_WithWhitespace_ShouldThrowDomainException()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        var act = () => product.SetName("   ");

        act.Should().Throw<DomainException>()
            .WithMessage("Product name cannot be empty.");
    }

    [Fact]
    public void SetName_ShouldTrimWhitespace()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        product.SetName("  New Name  ");

        product.Name.Should().Be("New Name");
    }

    [Fact]
    public void MarkAsDeleted_ShouldSetIsDeletedAndUpdateTimestamp()
    {
        var product = Product.Create("Test Product", 10, 99.90m);

        product.MarkAsDeleted();

        product.IsDeleted.Should().BeTrue();
        product.UpdatedAt.Should().NotBeNull();
        product.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
