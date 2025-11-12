using GraduationProject.Dtos.ProductDtos;
using GraduationProject.Models;
using GraduationProject.SpecParams;
using Session17Api.Response;

namespace GraduationProject.IServices
{
    public interface IProductService
    {
       public Task<ApiResponse> CreateAsync(ProductRequestDto productDto);
        public Task<ApiResponse> UpdateAsync(int id, ProductRequestDto productDto);
        public Task<ApiResponse> DeleteAsync(int id);
        public Task<ApiResponse> GetAsync(int id);
        public Task<ApiResponse>GetAllAsync(ProductSpecParams specParams);
        public Task<ApiResponse> AddAttachmentAsync(ProductAttachmentRequestDto requestDto);
        public Task<ApiResponse> DeleteAttachmentAsync(int id);
    }
}
