using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime;
using Amazon.S3;
using Food_Hub.Application.Abstraction.Customer;
using Food_Hub.Application.Abstraction.Authentication;
using Food_Hub.Application.Abstraction.InfrastructureRelatedServices;
using Food_Hub.Application.Abstraction.Merchant;
using Food_Hub.Application.Abstraction.Photo;
using Food_Hub.Application.Abstraction.S3;
using Food_Hub.Application.Abstraction.Profile.CustomerProfile;
using Food_Hub.Application.Abstraction.Profile.MerchantProfile;
using Food_Hub.Application.Implementation.Authentication;
using Food_Hub.Application.Implementation.Customer;
using Food_Hub.Application.Implementation.Merchant;
using Food_Hub.Application.Implementation.Photo;
using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Implementation.Repositories;
using Food_Hub.Infrastructure.Implementation.Services;
using Food_Hub.Infrastructure.Persistence;
using Food_Hub.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.IdentityModel.Tokens.Jwt;

namespace Food_Hub
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ---------------------------------------------
            // Controllers
            // ---------------------------------------------
            builder.Services.AddControllers();

            // ---------------------------------------------
            // Swagger
            // ---------------------------------------------
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Food-Hub API",
                    Description = "Food-Hub is a complete food ordering and delivery system.",
                    Contact = new OpenApiContact
                    {
                        Name = "Ahmed Ayad",
                        Email = "ahmed.ibrahim01974@gmail.com",
                        Url = new Uri("https://a7med3yad.netlify.app/")
                    },
                });

                // Add JWT Security Definition for Swagger
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token from AWS Cognito"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            // ========= 1) Read Cognito config =========
            var cognitoSection = builder.Configuration.GetSection("Cognito");
            var region = cognitoSection["Region"];
            var userPoolId = cognitoSection["UserPoolId"];
            var clientId = cognitoSection["ClientId"];
            var authority = cognitoSection["Authority"];

            // ========= 2) AWS Cognito client =========
            builder.Services.AddSingleton<IAmazonCognitoIdentityProvider>(_ =>
            {
                var awsRegion = RegionEndpoint.GetBySystemName(region);
                return new AmazonCognitoIdentityProviderClient(awsRegion);
            });

            // ========= 3) AWS S3 client =========
            var awsSection = builder.Configuration.GetSection("AWS");
            var awsRegionName = awsSection["Region"];
            var awsAccessKey = awsSection["AccessKey"];
            var awsSecretKey = awsSection["SecretKey"];

            builder.Services.AddSingleton<IAmazonS3>(_ =>
            {
                var credentials = new BasicAWSCredentials(awsAccessKey, awsSecretKey);
                var config = new AmazonS3Config
                {
                    RegionEndpoint = RegionEndpoint.GetBySystemName(awsRegionName)
                };
                return new AmazonS3Client(credentials, config);
            });

            // ========= 4) AuthService (Cognito) - registered with interface =========
            builder.Services.AddScoped<IAuthenticationService, AuthService>();
            builder.Services.AddScoped<AuthService>(); // Keep concrete registration for backward compatibility

            // ========= 5) LocalUserService (Infrastructure) =========
            builder.Services.AddScoped<ILocalUserService, LocalUserService>();

            // ========= 6) JWT Bearer (validate tokens from Cognito) =========
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear(); // Keep claim names as-is

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = authority;
                    options.Audience = clientId;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true
                    };
                });

            // ========= 7) Authorization Policies (Customer/Merchant roles from Cognito) =========
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("CustomerOnly", policy =>
                    policy.RequireClaim("custom:role", "Customer"));

                options.AddPolicy("MerchantOnly", policy =>
                    policy.RequireClaim("custom:role", "Merchant"));
            });

            // ---------------------------------------------
            // Data Protection
            // ---------------------------------------------
            builder.Services.AddDataProtection();

            // ---------------------------------------------
            // EF Core MySQL
            // ---------------------------------------------
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<FoodHubDbContext>(options =>
            {
                // Use stable MySqlServerVersion instead of AutoDetect
                // This prevents design-time errors when database is not available for migrations
                options.UseMySql(
                    connectionString,
                    new MySqlServerVersion(new Version(8, 0, 39)), // Stable version
                    mySqlOptions =>
                    {
                        mySqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                    });

                if (builder.Environment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });

            // ---------------------------------------------
            // Identity (for local Users in DB)
            // ---------------------------------------------
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
            })
            .AddEntityFrameworkStores<FoodHubDbContext>()
            .AddDefaultTokenProviders();

            // ---------------------------------------------
            // Services / Repositories
            // ---------------------------------------------
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // Authentication (already registered above at lines 122-123)
            // builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            
            // Profile Services
            builder.Services.AddScoped<ICustomerProfileService, CustomerProfileService>();
            builder.Services.AddScoped<IMerchantProfileService, MerchantProfileService>();
            
            // Business Services
            builder.Services.AddScoped<IMerchantService, MerchantService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            
            // Photo Services
            builder.Services.AddScoped<IPhotoAccessorService, PhotoAccessorService>();
            builder.Services.AddScoped<IPhotoService, PhotoService>();
            builder.Services.AddScoped<IFileStorageService, S3FileStorageService>();
            
            // Custom Repositories
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IProductPhotoCustomRepository, ProductPhotoCustomRepository>();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<ICacheService, CacheService>();

            // ---------------------------------------------
            // CORS
            // ---------------------------------------------
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policyBuilder =>
                {
                    policyBuilder
                        .SetIsOriginAllowed(origin =>
                        {
                            if (origin.StartsWith("https://karim-mahmoud139.github.io/")) return true;
                            if (origin.StartsWith("http://localhost:") ||
                                origin.StartsWith("http://127.0.0.1:")) return true;
                            if (origin == "null") return true;
                            return false;
                        })
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            // ---------------------------------------------
            // Build app
            // ---------------------------------------------
            var app = builder.Build();

            // ---------------------------------------------
            // Swagger (enabled in all environments)
            // ---------------------------------------------
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Food-Hub API v1");
                c.RoutePrefix = "swagger";
            });

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
