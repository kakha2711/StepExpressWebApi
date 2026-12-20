
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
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

            //აქიდან იწყება დამატება კოდში

            builder.Services.AddDbContext<StepExpresDbContext>(options =>
                                 {  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });


            


            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            //---------------------------------------



            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "School API",
                    Version = "v1"
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                options.AddSecurityRequirement(document =>

                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                             "Bearer",
                             document)] = []
                    });

            });



            //-----------------------------------

            //Identity იწყება აქიდან
            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StepExpresDbContext>();


            //Identity მთავრდება აქ

            //service start
            builder.Services.AddScoped<IAuthService, AuthService>();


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


            var jwtKey = builder.Configuration["Jwt:Key"];
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });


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
