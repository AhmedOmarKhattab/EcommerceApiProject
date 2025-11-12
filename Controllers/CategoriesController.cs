using GraduationProject.Dtos.CategoryDtos;
using GraduationProject.Helpers;
using GraduationProject.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GraduationProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            this._categoryService = categoryService;
        }
        [HttpGet]
        [Cached(30)]
        public async Task<ActionResult> GetAllAsync()
        {
            var result = await _categoryService.GetAllAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult>GetByIdAsync(int id)
        {
            var result=await _categoryService.GetAsync(id);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult>CreateAsync(CategoryRequestDto requestDto)
        {
            var result=await _categoryService.CreateAsync(requestDto);  
            return Ok(result);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>UpdateAsync(int id, CategoryRequestDto requestDto)
        {
            var result=await _categoryService.UpdateAsync(id, requestDto);
            if (result.StatusCode == 404)
                return NotFound(result);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult>DeleteAsync(int id)
        {
            var result=await _categoryService.DeleteAsync(id);
            if(result.StatusCode==404)
                return NotFound(result);
            return Ok(result);
        }


    }
}
