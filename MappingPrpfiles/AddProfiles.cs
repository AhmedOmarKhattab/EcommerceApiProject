
using GraduationProject.Dtos.ProductDtos;
using GraduationProject.Models;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BrightMinds.Services.ApplicationServicesConfigrations
{
    public static class AddProfiles
    {

        public static IServiceCollection AddApplicationProfiles(this IServiceCollection services, IConfiguration configuration)
        {
            var baseUrl = configuration["ApiBaseUrl"];
            // services.AddAutoMapper(m => m.AddProfile(new StoryProfile(configuration)));


            TypeAdapterConfig<Product, ProductResponseDto>
            .NewConfig()
            .Map(dest => dest.CategoryName, src => src.Category.Name)
            .Map(dest => dest.ImageUrl, src => $"{baseUrl}/files/ProductImages/{src.ImageUrl}");




            TypeAdapterConfig<ProductAttachment, ProductAttachmentResponseDto>
              .NewConfig()
              .Map(dest => dest.AttachmentUrl, src => $"{baseUrl}/files/ProductAttachments/{src.AttachmentUrl}");







            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly()); 
       
            return services;
        } 

      


    }
}
