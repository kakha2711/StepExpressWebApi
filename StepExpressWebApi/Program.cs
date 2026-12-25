using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StepExpressWebApi.Extention;
using System.Text;
using WebExpress.Application.Profiles;
using WebExpress.Application.Service.Implementations;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure;
using WebExpress.Infrastructure.Data;
using WebExpress.Infrastructure.Identity;
using WebExpress.Infrastructure.Repository;

namespace StepExpressWebApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

           
            builder.Services.AddDbContext<StepExpresDbContext>(options =>
                                 { options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });


            builder.Services.AddApplicationServices();
            builder.Services.AddAuthServices(builder.Configuration);
            builder.Services.AddSwaggerServices();
            builder.Services.AddCorsServices();

            builder.Services.AddEndpointsApiExplorer();
          

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                //ესეც დავამატე აქედან
                app.UseSwagger();
                app.UseSwaggerUI();

                //ესეც დავამატე აქამდე
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                await RoleSeeder.SeedRoleAsync(scope.ServiceProvider);
            }

            app.Run();
        }
    }
}
