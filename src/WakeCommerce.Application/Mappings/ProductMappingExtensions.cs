using WakeCommerce.Application.DTOs;
using WakeCommerce.Domain.Common;
using WakeCommerce.Domain.Entities;

namespace WakeCommerce.Application.Mappings;

public static class ProductMappingExtensions
{
    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Stock,
            product.Value,
            product.CreatedAt,
            product.UpdatedAt);
    }

    public static PagedResponse<ProductResponse> ToPagedResponse(this PagedResult<Product> pagedResult)
    {
        return new PagedResponse<ProductResponse>(
            pagedResult.Items.Select(p => p.ToResponse()).ToList(),
            pagedResult.TotalCount,
            pagedResult.Page,
            pagedResult.PageSize,
            pagedResult.TotalPages,
            pagedResult.HasPreviousPage,
            pagedResult.HasNextPage);
    }
}
