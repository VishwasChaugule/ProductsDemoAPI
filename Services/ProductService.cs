using System;
using System.Text.Json;

namespace ProductDemoAPI.Services
{
	public class ProductService : IProductService
	{
		private readonly string filePath = "Products.json";
		
		public ProductService()
		{
		}

        public async Task<List<Product>> GetProducts()
		{
			List<Product> products = new List<Product>();

			try
            {
                products = GetProductsFromJsonFile();

                return products;
            }
            catch (Exception ex)
			{
				Console.WriteLine($"Exception while getting products: {ex.Message}");
				throw;
			}
		}

        private List<Product> GetProductsFromJsonFile()
        {
            List<Product> products;
            string jsonString = File.ReadAllText(filePath);

            products = JsonSerializer.Deserialize<List<Product>>(jsonString);
            return products;
        }

        public async Task<Product> GetProductById(int id)
        {
            Product product = null;

            try
            {
                List<Product> products = GetProductsFromJsonFile();
                if (products != null)
                    product = products.FirstOrDefault(p => p.Id == id);
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception at get product by id {ex.Message}");
                throw;
            }
        }

        public async Task<Product> AddProduct(Product product)
        {
            try
            {
                List<Product> products = GetProductsFromJsonFile();
                product.Id = products.Any() ? products.Max(p => p.Id) + 1 : 1;
                if (products != null)
                    products.Add(product);
                else
                {
                    products = new List<Product>
                    {
                        product
                    };
                }

                string jsonString = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(filePath, jsonString);
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while add product {ex.Message}");
                throw;
            }
        }

        public async Task<Product> UpdateProduct(int id, Product updatedProduct)
        {
            try
            {
                List<Product> products = GetProductsFromJsonFile();
                Product product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    product.Name = updatedProduct.Name;
                    product.Description = updatedProduct.Description;
                    product.Catagory = updatedProduct.Catagory;
                    product.Price = updatedProduct.Price;

                    string jsonString = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });

                    File.WriteAllText(filePath, jsonString);
                }   
                else
                {
                    return null;
                }

                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while updating product {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RemoveProduct(int id)
        {
            try
            {
                List<Product> products = GetProductsFromJsonFile();
                Product product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    products = products.Where(p => p.Id != product.Id).ToList();

                    string jsonString = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });

                    File.WriteAllText(filePath, jsonString);
                }
                else
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception at remove product {ex.Message}");
                throw;
            }
        }
    }
}

