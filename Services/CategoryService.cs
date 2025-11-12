using BrightMinds.Services.ApplicationServicesConfigrations;
using GraduationProject.Dtos.CategoryDtos;
using GraduationProject.IServices;
using GraduationProject.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MimeKit.Tnef;
using Session17Api.DataAccess;
using Session17Api.Response;
using System.Formats.Tar;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GraduationProject.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly EcommerceContext _appContext;

        public CategoryService(EcommerceContext appContext)
        {
            this._appContext = appContext;
        }
        public async Task<ApiResponse> CreateAsync(CategoryRequestDto categoryRequestDto)
        {
            var category = categoryRequestDto.Adapt<Category>();
            await _appContext.Categories.AddAsync(category);
            await _appContext.SaveChangesAsync();
            return new ApiResponse(201);

        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var category=await _appContext.Categories.FirstOrDefaultAsync(c=>c.Id == id);
            if (category == null)
                return new ApiResponse(404);
            _appContext.Categories.Remove(category);    
            await _appContext.SaveChangesAsync();
            return new ApiResponse(202);
        }

        public async Task<ApiResponse> GetAllAsync()
        {
            var categories=await _appContext.Categories.ToListAsync();
            var data = categories.Adapt<IReadOnlyList<CategoryResponseDto>>();
            return new ApiResponse(200,null,data);

        }

        public async Task<ApiResponse> GetAsync(int id)
        {
            var category = await _appContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
                return new ApiResponse(404);
            var data = category.Adapt<CategoryResponseDto>();
            return new ApiResponse(200,null,data);  
        }

        public async Task<ApiResponse> UpdateAsync(int id, CategoryRequestDto categoryRequestDto)
        {
           var category = await _appContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
                return new ApiResponse(404);
            category.Name=categoryRequestDto.Name;
            await _appContext.SaveChangesAsync();

            

            return new ApiResponse(200,"Updated Successfully");
              
        }

     

    }
}
