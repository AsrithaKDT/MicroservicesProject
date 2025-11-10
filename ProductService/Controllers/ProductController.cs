using Microsoft.AspNetCore.Mvc;
using ProductService.Models;
using ProductService.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/<ProductController>
        [HttpGet]
        public async Task<IActionResult>Get()
        {
            var products = await _productService.GetProductinfosAsync();
            return Ok(products);
           
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _productService.GetbyId(id);
            if (product == null) 
                return NotFound();

            return Ok(product);
        }

        // POST api/<ProductController>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Productinfo product)
        {
            var newProduct = await _productService.CreateProduct(product);
            return CreatedAtAction(nameof(Get), new { id = newProduct.Id }, newProduct);
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        
        public async Task<IActionResult> Update(int id, [FromBody] Productinfo product)
        {
            var success = await _productService.UpdateProduct(id, product);

            if (!success)
                return NotFound();

            return NoContent();
        }


        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _productService.DeleteProduct(id);
            return NoContent();
        }
    }
}
