
using GraduationProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Session17Api.DataAccess;
using Session17Api.Models;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GraduationProject.Extensions
{
    public static class DataSeeding
    {
        public static async Task<WebApplication> SeedAppData(this WebApplication application, EcommerceContext context, UserManager<AppUser> userManager)
        {
            if (!context.Categories.Any())
            {
                var categories = new List<Category>()
                {
                      new Category()
                    {
                        Name = "Mobiles"
                    },
                      new Category() {

                      Name="Tablets"
                      }
                };
              await context.AddRangeAsync(categories); 
              await context.SaveChangesAsync();
            }
            if (!context.Products.Any())
            {
                var cateogryId = await context.Categories.Select(c => c.Id).FirstOrDefaultAsync();

                var product = new Product()
                {
                    Name = "Product 1",
                    Price = 500,
                    Quantity = 200,
                    Description = "it is a test product",
                    CategoryId = cateogryId,
                    ImageUrl = "ed352a20-a9a8-4d81-8b3a-1750b0452107download (1)"
                };

                await context.AddAsync(product);
                await context.SaveChangesAsync();
            }


            return application;
        }
    }


}
