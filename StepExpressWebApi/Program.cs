
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebExpress.Application.Profiles;
using WebExpress.Application.Service.Implementations;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure;
using WebExpress.Infrastructure.Data;
using WebExpress.Infrastructure.Repository;

namespace StepExpressWebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //აქიდან იწყება დამატება კოდში

            builder.Services.AddDbContext<StepExpresDbContext>(options =>
                                 {  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });


            builder.Services.AddScoped<IAuthService, AuthService>();


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Identity იწყება აქიდან
            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddEntityFrameworkStores<StepExpresDbContext>();


            //Identity მთავრდება აქ

            //service start
            builder.Services.AddScoped<IDriverService, DriverService>();
            builder.Services.AddScoped<IDriverRepository, DriverRepository>();

            builder.Services.AddScoped<ITruckService, TruckService>();
            builder.Services.AddScoped<ITruckRepository, TruckRepository>();

            builder.Services.AddScoped<IRouteService, RouteService>();
            builder.Services.AddScoped<IRouteRepository, RouteRepository>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(am =>
            {
                am.AddProfile<DriverProfile>();
                am.AddProfile<TruckProfile>();
                am.AddProfile<RouteProfile>();
                am.AddProfile<UserProfile>();
            });

            //service end






            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAll", builder =>
            //    {
            //        builder.AllowAnyOrigin()
            //               .AllowAnyMethod()
            //               .AllowAnyHeader();
            //    });
            //});

            //აქამდე დასრულდა დამატება კოდში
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

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
