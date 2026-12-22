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

    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DtoOrderPresentation?>> Get(int id)
        {
            Order? order = await _orderService.GetByIdAsync(id);
            if(order == null)
                return NotFound();

            DtoOrderPresentation dtoOrder = _mapper.Map<DtoOrderPresentation>(order);
            return Ok(dtoOrder);
        }

        [HttpPost]
        public async Task<ActionResult<DtoOrderPresentation>> Post(DtoOrderForCreate dtoNewOrder)
        {
            Order newOrder = _mapper.Map<Order>(dtoNewOrder);

            Order? order = await _orderService.AddAsync(newOrder);
            if (order == null)
            {
                return BadRequest("Failed to create order");
            }

            DtoOrderPresentation dtoOrder = _mapper.Map<DtoOrderPresentation>(order);

            return CreatedAtAction(nameof(Get), new { id = dtoOrder.Id }, dtoOrder);
        }
    }
}
