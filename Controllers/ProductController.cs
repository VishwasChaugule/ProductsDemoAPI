using Microsoft.AspNetCore.Mvc;
using ProductDemoAPI.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductDemoAPI.Controllers
{
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<List<Product>>> Get()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }

        // GET api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        // POST api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Post([FromBody]Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid Data");

            var createdProduct = await _productService.AddProduct(product);

            return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
        }

        // PUT api/products/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> Put(int id, [FromBody]Product updatedProduct)
        {
            if (id != updatedProduct.Id)
                return BadRequest("ID mismatch");
            var product = await _productService.UpdateProduct(id, updatedProduct);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // DELETE api/products/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Product>> Delete(int id)
        {
            var product = await _productService.RemoveProduct(id);
            if (product == null)
                return NotFound();

            return NoContent();
        }
    }
}

