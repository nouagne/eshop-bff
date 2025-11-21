using System.Net.Http.Json;
using BFF.Shared.DTOs;

namespace BFF.Shared.Services.Catalog;

public class CatalogService : ICatalogService
{
    private readonly IHttpClientFactory httpClientFactory;

    public CatalogService(IHttpClientFactory _httpClientFactory)
    {
        httpClientFactory = _httpClientFactory;
    }
    
    public async Task<IEnumerable<ProductDTO>?> GetProducts()
    {
        try
        {
            var client = httpClientFactory.CreateClient("catalogService");
        
            var products =  await client.GetFromJsonAsync<IEnumerable<ProductDTO>>($"api/Products");
            return products;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }
}