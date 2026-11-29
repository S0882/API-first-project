using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repository.DB;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<Order?>> Get(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if(order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<Order?>> Post(Order newOrder)
        {
                var order = await _orderService.AddAsync(newOrder);
                return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }
    }
}
