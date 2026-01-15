using Microsoft.EntityFrameworkCore;
using Repositories;
using Service;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Service.DTOs;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Service.PasswordHasher;
using AutoMapper;
using FluentValidation;
using Service.UserValidators;
using Microsoft.Extensions.DependencyInjection;
using Domain.Abstraction;
using Microsoft.OpenApi.Models;

namespace Auth;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddValidatorsFromAssemblyContaining<Program>();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHttpContextAccessor();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<AppDbContext>(options=>options.UseNpgsql(connectionString));
        builder.Services.AddScoped<IUserRepository,UserRepository>();
        builder.Services.AddScoped<IUserService,UserService>();
        builder.Services.AddTransient<IPasswordHasher,PasswordHasher>();
        builder.Services.AddTransient<JWTTokenHandler>();
        builder.Services.Configure<JWTOptions>(builder.Configuration.GetSection("JWTOptions"));
        builder.Services.AddAuthentication(
            options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }
            ).AddJwtBearer(options =>
            {
                var jwtOptions = builder.Configuration.GetSection("JWTOptions").Get<JWTOptions>();
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"])),
                    RoleClaimType=ClaimTypes.Role,
                    NameClaimType=ClaimTypes.NameIdentifier
                };
                 
               /* options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["my_cookies"];
                        return Task.CompletedTask;
                    }
                };*/
            });
        builder.Services.AddAutoMapper(cfg => { },AppDomain.CurrentDomain.GetAssemblies());
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Description = "enter token",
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
                    Reference=new OpenApiReference
                    {
                        Type=ReferenceType.SecurityScheme,
                        Id="Bearer"
                    }
                },
                Array.Empty<string>()

                }
            });
        });
        var app = builder.Build();
        using (var scope=app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }
        // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

       // app.UseHttpsRedirection();
        app.UseMiddleware<ExceptionHandler>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseResponseCaching();
        app.MapControllers();

        app.Run();
    }
}
