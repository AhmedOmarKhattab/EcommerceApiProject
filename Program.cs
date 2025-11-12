
using BrightMinds.Services.ApplicationServicesConfigrations;
using GraduationProject.Extensions;
using GraduationProject.IServices;
using GraduationProject.MiddleWares;
using GraduationProject.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Session17Api.DataAccess;
using Session17Api.IServices;
using Session17Api.Models;
using Session17Api.Services;
using System.Text;
using System.Text.Json.Serialization;

namespace Session17Api
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers() 
           .AddJsonOptions(options =>
             {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
             });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddMemoryCache();


            builder.Services.AddValidationErrorResponseHelper();



            builder.Services.AddApplicationProfiles(builder.Configuration) ;

            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedEmail = false;
            })
                    .AddEntityFrameworkStores<EcommerceContext>()
                    .AddDefaultTokenProviders();


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(
           options =>
           {
               options.TokenValidationParameters = new TokenValidationParameters()
               {
                   ValidateIssuer = true,
                   ValidIssuer =builder.Configuration["JWT:ValidIssuer"],
                   ValidateAudience = true,
                   ValidAudience =builder.Configuration["JWT:ValidAudience"],
                   ValidateLifetime = true,
                   ValidateIssuerSigningKey = true,
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
               };

           }

           );


            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IResponseCacheService, ResponseCacheService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<IOrderService, OrderService>();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddDbContext<EcommerceContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));


            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", policy =>
                {
                    policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });




            //builder.Services.AddScoped<INotificationService, SmsNotificationService>();

            var app = builder.Build();
            await app.UpdateDatabase();
            app.UseMiddleware<ExceptionMiddleware>();
            // Configure the HTTP request pipeline.
          // if (app.Environment.IsDevelopment())
           // {
                app.UseSwagger();
                app.UseSwaggerUI();
            //}
            app.UseStatusCodePagesWithReExecute("/errors/{0}");
            app.UseCors("CorsPolicy");


            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseStaticFiles();
            //app.mapro
            app.MapControllers();
            app.MapGet("/api/product", () => new[]
{ "Book", "Pen" });
            app.Run();
        }
    }
}
