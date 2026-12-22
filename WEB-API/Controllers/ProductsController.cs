using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Entities;
using Services;
using AutoMapper;
using DTOs;
using System.Drawing.Printing;

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        // GET: ProductController
        [HttpGet]
        public async Task<ActionResult<List<DtoProductPresentation>>> Get([FromQuery] string? description,
            [FromQuery] int? minPrice, [FromQuery] int? maxPrice, [FromQuery] int[]? categoryIds, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (products, total) =  await _productService.GetAsync(description, minPrice, maxPrice, categoryIds, pageNumber, pageSize);
            List<DtoProductPresentation> dtoProducts = _mapper.Map<List<Product>, List<DtoProductPresentation>>(products);

            return Ok( new { products = dtoProducts, total });
        }

        // GET: ProductController/Details/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DtoProductPresentation>> Get(int id)
        {
            Product? product = await _productService.GetByIdAsync(id);
            if(product == null)
                return NotFound();

            DtoProductPresentation dtoProduct = _mapper.Map<DtoProductPresentation>(product);
            return Ok(dtoProduct);
        }
    }
}
