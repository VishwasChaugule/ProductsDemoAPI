using System;
namespace ProductDemoAPI.Services
{
	public interface IProductService
	{
        Task<Product> GetProductById(int id);
        Task<List<Product>> GetProducts();
        Task AddProduct(Product product);
        Task<Product> UpdateProduct(int id, Product product);
        Task<Product> RemoveProduct(int id);
    }
}

