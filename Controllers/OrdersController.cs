using GraduationProject.Dtos.OrderDtos;
using GraduationProject.IServices;
using GraduationProject.SpecParams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GraduationProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            this._orderService = orderService;
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult>CreateAsync(OrderRequestDto requestDto)
        {
            var result=await _orderService.CreateAsync(requestDto);
            if (result.StatusCode == 400)
                return BadRequest(result);
            return Ok(result);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetAllAsync([FromQuery]OrderSpecParams specParams)
        {
            var result=await _orderService.GetAllAsync(specParams);
            return Ok(result);
        }
        [HttpGet("userOrders")]
        [Authorize]
        public async Task<ActionResult> GetUserOrdersAsync([FromQuery] OrderSpecParams specParams)
        {
            var result=await _orderService.GetUserOrdersAsync(specParams);
            return Ok(result);
        }
        [HttpGet("{orderNumber}")]
        public async Task<ActionResult>GetOrderAsync(string orderNumber )
        {
            var result=await _orderService.GetOrderByIdAsync(orderNumber);
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpPut("payment-status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>UpdatePaymentStatusAsync(UpdatePaymentStatusDto updatePayment)
        {
            var result = await _orderService.UpdatePaymentStatusAsync(updatePayment);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPut("delivery-status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateDeliveryStatusAsync(UpdateDeliveryStatusDto updatePayment)
        {
            var result = await _orderService.UpdateDeliveryStatus(updatePayment);
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }


    }
}
