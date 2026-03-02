using WakeCommerce.Domain.Common;
using WakeCommerce.Domain.Entities;

namespace WakeCommerce.Domain.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<PagedResult<Product>> GetAllAsync(string? search, string? sortBy, string? order, int page, int pageSize);
    Task AddAsync(Product product);
    void Update(Product product);
}
