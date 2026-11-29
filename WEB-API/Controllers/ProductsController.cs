using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Repository.DB;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: ProductController
        [HttpGet]
        public async Task<ActionResult<List<Product>>> Get()
        {
            var products =  await _productService.GetAsync();
            return Ok(products);
        }

        // GET: ProductController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product?>> Get(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }
    }
}
