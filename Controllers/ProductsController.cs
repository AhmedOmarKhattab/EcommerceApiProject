using GraduationProject.Dtos.ProductDtos;
using GraduationProject.Helpers;
using GraduationProject.IServices;
using GraduationProject.SpecParams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GraduationProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            this._productService = productService;
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>CreateAsync([FromForm]ProductRequestDto requestDto)
        {
            var result= await _productService.CreateAsync(requestDto);
            if (result.StatusCode == 400)
                return BadRequest(result);
            return Ok(result);
        }
        [HttpGet]
        [Cached(100)]
        public async Task<ActionResult>GetAllAsync([FromQuery]ProductSpecParams specParams)
        {
            var result=await _productService.GetAllAsync(specParams); 
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult>GetAsync(int id)
        {
            var result=await _productService.GetAsync(id);
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>UpdateAsync(int id,[FromForm]ProductRequestDto requestDto)
        {
            var result=await _productService.UpdateAsync(id,requestDto);
            if(result.StatusCode ==404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>DeleteAsync(int id)
        {
            var result = await _productService.DeleteAsync(id);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost("attachment")]
        public async Task<ActionResult>AddAttachmentAsync([FromForm]ProductAttachmentRequestDto requestDto)
        {
            var result=await _productService.AddAttachmentAsync(requestDto);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }

        [HttpDelete("attachment{id}")]
        public async Task<ActionResult> DeleteAttachmentAsync(int id)
        {
            var result = await _productService.DeleteAttachmentAsync(id);
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }

    }
}
