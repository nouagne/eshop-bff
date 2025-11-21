using BFF.Shared.DTOs;

namespace BFF.Shared.Services.Catalog;

public interface ICatalogService
{
    Task<IEnumerable<ProductDTO>?> GetProducts();
}