using WakeCommerce.Application.DTOs;
using WakeCommerce.Domain.Common;

namespace WakeCommerce.Application.Interfaces;

public interface IProductService
{
    Task<Result<ProductResponse>> GetByIdAsync(int id);
    Task<Result<PagedResponse<ProductResponse>>> GetAllAsync(ProductQueryParameters parameters);
    Task<Result<ProductResponse>> CreateAsync(CreateProductRequest request);
    Task<Result<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request);
    Task<Result> DeleteAsync(int id);
}
