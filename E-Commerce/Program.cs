using E_Commerce.Core.Repository.Contracts;
using E_Commerce.Repository;
using E_Commerce.Repository.Data;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Core;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Helpers;
using E_Commerce.Service;
using E_Commerce.Middlewares;
using StackExchange.Redis;
using Microsoft.AspNetCore.Identity;
using E_Commerce.Core.Entities.Identity;
using E_Commerce.Repository.IdentityData.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(
                //g =>
            //{
            //    g.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

            //    g.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            //    {
            //        Name = "Authorization",
            //        Type = SecuritySchemeType.ApiKey,
            //        Scheme = "Bearer",
            //        BearerFormat = "JWT",
            //        In = ParameterLocation.Header,
            //        Description = "Enter 'Bearer' [space] and then your valid token in the text input below."
            //    });
            //    g.AddSecurityRequirement(new OpenApiSecurityRequirement {
            //        {
            //          new OpenApiSecurityScheme
            //          {
            //              Reference=new OpenApiReference
            //              {
            //                  Type=ReferenceType.SecurityScheme,
            //                  Id="Bearer"
            //              }
            //          },
            //          new string[]{}
            //        }
                  
            //    });


            //}
            );
            //Add DI For Database StoreDbContext
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"));
            });

            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("identityconnection"));
            });

            //adding DI For Database For Redis
            builder.Services.AddScoped<IConnectionMultiplexer>((ServiceProvider) =>
            {
                var connection = builder.Configuration.GetConnectionString("redis");
                return ConnectionMultiplexer.Connect(connection);
            });


            builder.Services.AddIdentity<UserApp, IdentityRole>(options =>
            {
                options.Password.RequiredUniqueChars = 2;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
            }).AddEntityFrameworkStores<AppIdentityDbContext>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:audience"],
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:issuer"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:secretkey"])),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromHours(double.Parse(builder.Configuration["JWT:durationinhoure"]))
                };
            }).AddJwtBearer("X", option =>
            {

            })
            .AddCookie("xx", option =>
            {

            });

            //DI
            builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            builder.Services.AddScoped(typeof(ICartRepository),typeof(CartRepository));
            builder.Services.AddScoped(typeof(IProductService), typeof(ProductService));
            builder.Services.AddScoped(typeof(IBrandService), typeof(BrandService));
            builder.Services.AddScoped(typeof(ICategoryService), typeof(CategoryService));
            builder.Services.AddScoped(typeof(IWishListService), typeof(WishListService));
            builder.Services.AddScoped(typeof(IAuthService), typeof(AuthService));
            builder.Services.AddScoped(typeof(IOrderService), typeof(OrderService));
            builder.Services.AddScoped(typeof(IDeliveryMethodService), typeof(DeliveryMethodService));
            

            builder.Services.AddAutoMapper(typeof(MappingProfiles));

            var app = builder.Build();

            using var Scope=app.Services.CreateScope(); //Dispose Scope

            var service=Scope.ServiceProvider;

            var _DbContext=service.GetRequiredService<StoreDbContext>();
            var _IdentityDbContext=service.GetRequiredService<AppIdentityDbContext>();
            var LoggerFactory = service.GetRequiredService<ILoggerFactory>();
            try
            {
                await _DbContext.Database.MigrateAsync(); //update Database
                Console.WriteLine("Database succesfuly mygrated");
                await _IdentityDbContext.Database.MigrateAsync(); //update Database
                Console.WriteLine("Identity Database succesfuly mygrated");
                await StoreContextSeed.SeedAsync(_DbContext); //Data Seeding
                Console.WriteLine("Database succesfuly seeding");
            }
            catch(Exception ex)
            {
                var Logger = LoggerFactory.CreateLogger<Program>();
                Logger.LogError(ex, "an error occur during apply missed migration");
            }

            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExpiationMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(
                    //c =>
                //{
                //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                //    c.RoutePrefix = string.Empty;
                //}
                );
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();   //any Element in wwwroot

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}