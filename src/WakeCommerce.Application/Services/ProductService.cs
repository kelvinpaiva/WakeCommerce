using WakeCommerce.Application.DTOs;
using WakeCommerce.Application.Interfaces;
using WakeCommerce.Application.Mappings;
using WakeCommerce.Domain.Common;
using WakeCommerce.Domain.Entities;
using WakeCommerce.Domain.Interfaces;

namespace WakeCommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return Result<ProductResponse>.Failure("Product not found.");

        return Result<ProductResponse>.Success(product.ToResponse());
    }

    public async Task<Result<PagedResponse<ProductResponse>>> GetAllAsync(ProductQueryParameters parameters)
    {
        var pagedResult = await _productRepository.GetAllAsync(
            parameters.Search,
            parameters.SortBy,
            parameters.Order,
            parameters.Page,
            parameters.PageSize);

        return Result<PagedResponse<ProductResponse>>.Success(pagedResult.ToPagedResponse());
    }

    public async Task<Result<ProductResponse>> CreateAsync(CreateProductRequest request)
    {
        var product = Product.Create(request.Name, request.Stock, request.Value);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return Result<ProductResponse>.Success(product.ToResponse());
    }

    public async Task<Result<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return Result<ProductResponse>.Failure("Product not found.");

        product.SetName(request.Name);
        product.SetStock(request.Stock);
        product.SetValue(request.Value);

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return Result<ProductResponse>.Success(product.ToResponse());
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return Result.Failure("Product not found.");

        product.MarkAsDeleted();
        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }
}
