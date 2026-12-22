using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using AutoMapper;
using DTOs;

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CategoriesController : ControllerBase
    {

        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        public CategoriesController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<DtoCategoryPresentation>>> Get()
        {
            List<Category> categories = await _categoryService.GetAsync();
            List<DtoCategoryPresentation> dtoCategories = _mapper.Map<List<Category>, List<DtoCategoryPresentation>>(categories);
            
            return Ok(dtoCategories);
        }
    }
}
