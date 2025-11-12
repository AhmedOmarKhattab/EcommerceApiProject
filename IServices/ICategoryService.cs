using GraduationProject.Dtos.CategoryDtos;
using Session17Api.Response;

namespace GraduationProject.IServices
{
    public interface ICategoryService
    {
        public Task<ApiResponse> CreateAsync(CategoryRequestDto categoryRequestDto);
        public Task<ApiResponse> UpdateAsync(int id, CategoryRequestDto categoryRequestDto);
        public Task<ApiResponse> DeleteAsync(int id);
        public Task<ApiResponse> GetAsync(int id);
        public Task<ApiResponse> GetAllAsync();
    }
}
