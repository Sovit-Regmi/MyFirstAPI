using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers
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

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto dto, CancellationToken cancellationToken)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedAccessException("User must be authenticated to create an order.");


            var order = await _orderService.CreateOrderAsync(dto.GameId, userId, dto, cancellationToken);
            return Ok(order);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedAccessException("User must be authenticated to view an order.");


            var order = await _orderService.GetOrderByIdAsync(id, userId, cancellationToken);
            return Ok(order);
        }
          
}}
