using System;
namespace ProductDemoAPI.Services
{
	public interface IProductService
	{
        Task<Product> GetProductById(int id);
        Task<List<Product>> GetProducts();
        Task<Product> AddProduct(Product product);
        Task<Product> UpdateProduct(int id, Product product);
        Task<bool> RemoveProduct(int id);
    }
}

