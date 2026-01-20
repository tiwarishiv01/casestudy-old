using HotelSysAPI.src.Configurations;
using HotelSysAPI.src.Data;
using HotelSysAPI.src.Utilities;
using HotelSysAPI.src.Middlewares;
using HotelSysAPI.src.Repositories;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configurations = builder.Configuration;

// Register configuration classes
services.Configure<JwtConfig>(configurations.GetSection("JwtConfig"));
services.Configure<MailSettings>(configurations.GetSection("EmailSettings"));
services.Configure<SwaggerConfig>(configurations.GetSection("SwaggerConfig"));

// Database Context
if (!builder.Environment.IsEnvironment("Testing"))
{
    services.AddDbContext<HotelDbContext>(options =>
        options.UseSqlServer(configurations.GetConnectionString("HotelSysDb")));
}

// CORS
services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// JWT Authentication
var jwtConfig = configurations.GetSection("JwtConfig");
var secretKey = jwtConfig.GetValue<string>("Secret");
services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});

// Controllers
services.AddControllers();

// Utility services
services.AddScoped<EmailService>();
services.AddScoped<JwtTokenGenerator>();
services.AddScoped<IChatbotService, ChatbotService>();

// Business services
services.AddScoped<NotificationService>();

// Repository registrations
services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IGuestRepository, GuestRepository>();
services.AddScoped<IRoomRepository, RoomRepository>();
services.AddScoped<IReservationRepository, ReservationRepository>();
services.AddScoped<IStaffRepository, StaffRepository>();
services.AddScoped<IInventoryRepository, InventoryRepository>();
services.AddScoped<IPaymentRepository, PaymentRepository>();
services.AddScoped<IBillRepository, BillRepository>();

// Swagger/OpenAPI
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HotelSysAPI", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

// Middlewares
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseMiddleware<JwtMiddleware>();

// HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed initial data (skip during testing)
if (!app.Environment.IsEnvironment("Testing"))
{
    DbSeeder.Seed(app.Services);
}

app.Run();