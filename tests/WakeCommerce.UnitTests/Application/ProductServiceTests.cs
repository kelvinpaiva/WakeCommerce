using FluentAssertions;
using Moq;
using WakeCommerce.Application.DTOs;
using WakeCommerce.Application.Services;
using WakeCommerce.Domain.Common;
using WakeCommerce.Domain.Entities;
using WakeCommerce.Domain.Interfaces;

namespace WakeCommerce.UnitTests.Application;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _service = new ProductService(_repositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldReturnSuccess()
    {
        var request = new CreateProductRequest("Test Product", 10, 99.90m);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Test Product");
        result.Data.Stock.Should().Be(10);
        result.Data.Value.Should().Be(99.90m);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ShouldReturnSuccess()
    {
        var product = Product.Create("Test Product", 10, 99.90m);
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var result = await _service.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Test Product");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ShouldReturnFailure()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(999);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Product not found.");
    }

    [Fact]
    public async Task UpdateAsync_WhenProductExists_ShouldReturnSuccess()
    {
        var product = Product.Create("Old Name", 5, 50m);
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var request = new UpdateProductRequest("New Name", 20, 100m);
        var result = await _service.UpdateAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("New Name");
        result.Data.Stock.Should().Be(20);
        result.Data.Value.Should().Be(100m);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ShouldReturnFailure()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var request = new UpdateProductRequest("New Name", 20, 100m);
        var result = await _service.UpdateAsync(999, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Product not found.");
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_ShouldReturnSuccess()
    {
        var product = Product.Create("Test Product", 10, 99.90m);
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.DeleteAsync(1);

        result.IsSuccess.Should().BeTrue();
        product.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductDoesNotExist_ShouldReturnFailure()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var result = await _service.DeleteAsync(999);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Product not found.");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedResponse()
    {
        var products = new List<Product>
        {
            Product.Create("Product A", 10, 50m),
            Product.Create("Product B", 20, 100m)
        };
        var pagedResult = new PagedResult<Product>(products, 2, 1, 10);
        _repositoryMock.Setup(r => r.GetAllAsync(null, null, null, 1, 10)).ReturnsAsync(pagedResult);

        var parameters = new ProductQueryParameters { Page = 1, PageSize = 10 };
        var result = await _service.GetAllAsync(parameters);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.TotalCount.Should().Be(2);
    }
}
