using GraduationProject.Dtos.ProductDtos;
using GraduationProject.IServices;
using GraduationProject.Models;
using GraduationProject.SpecParams;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Org.BouncyCastle.Bcpg;
using Session17Api.DataAccess;
using Session17Api.Dtos;
using Session17Api.Helpers;
using Session17Api.Response;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;

namespace GraduationProject.Services
{
    public class ProductService : IProductService
    {
        private readonly EcommerceContext _context;

        public ProductService(EcommerceContext context)
        {
            this._context = context;
        }
        public async Task<ApiResponse> AddAttachmentAsync(ProductAttachmentRequestDto requestDto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(c => c.Id == requestDto.ProductId);
            if (product == null)
                new ApiResponse(404, "Product not found");

            var attachment = requestDto.Adapt<ProductAttachment>();
            attachment.AttachmentUrl = await DocumentSetting.UploadFile(requestDto.AttachmentUrl, "ProductAttachments");
            await _context.AddAsync(attachment);    
            await _context.SaveChangesAsync();
            return new ApiResponse(201);

        }

        public async Task<ApiResponse> CreateAsync(ProductRequestDto productDto)
        {
            if (productDto.ImageUrl == null)
                return new ApiResponse(400, "Image is Required");
            var product = productDto.Adapt<Product>();
            product.ImageUrl = await DocumentSetting.UploadFile(productDto.ImageUrl, "ProductImages");
            await _context.AddAsync(product);
            await _context.SaveChangesAsync();

            return new ApiResponse(201);
        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
                return new ApiResponse(404);

             _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return new ApiResponse(202);
        }

        public async Task<ApiResponse> DeleteAttachmentAsync(int id)
        {
            var attachment=await _context.ProductAttachments.FirstOrDefaultAsync(c=> c.Id == id);
            if (attachment == null)
                return new ApiResponse(404);
            await DocumentSetting.DeleteFile(attachment.AttachmentUrl, "ProductAttachments");
            _context.ProductAttachments.Remove(attachment);
            await _context.SaveChangesAsync();
            return new ApiResponse(202);
        }

        public async Task<ApiResponse> GetAllAsync(ProductSpecParams specParams)
        {
            var query = _context.Products.AsQueryable();
            if (specParams.CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == specParams.CategoryId);
            if (!string.IsNullOrEmpty(specParams.SearchName))
                query = query.Where(c => c.Name.ToLower().Contains(specParams.SearchName.Trim().ToLower()));
                //"%ar%"

                var products=await query
                .Skip((specParams.PageIndex-1)*specParams.PageSize)
                .Take(specParams.PageSize)
                .Include(c=>c.Category)
                .ToListAsync();
            var count=await query.CountAsync();

            var data = products.Adapt<IReadOnlyList<ProductResponseDto>>();
            var response=new Pagination(specParams.PageSize,specParams.PageIndex,count,data);

            return new ApiResponse(200,null, response);
        }

        public async Task<ApiResponse> GetAsync(int id)
        {
            var product = await _context.Products
                .Include(c=>c.Category)
                .Include(c=>c.Attachments)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
                return new ApiResponse(404);

            var data = product.Adapt<ProductResponseDto>();
            return new ApiResponse(200, null, data);

        }

        public  async Task<ApiResponse> UpdateAsync(int id, ProductRequestDto productDto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
                return new ApiResponse(404);
            product.Name=productDto.Name;
            product.Description=productDto.Description;
            product.Price=productDto.Price;
            product.Quantity =productDto.Quantity;
            product.CategoryId=productDto.CategoryId;
            if(productDto.ImageUrl!=null)
            {
                await DocumentSetting.DeleteFile(product.ImageUrl, "ProductImages");
                product.ImageUrl = await DocumentSetting.UploadFile(productDto.ImageUrl, "ProductImages");
            }
            await _context.SaveChangesAsync();
            return new ApiResponse(200,"Updated Succesfully");

        }
    }
}
