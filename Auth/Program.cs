using Entities;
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


namespace Auth
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpContextAccessor();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddDbContext<UserDbContext>(options=>options.UseNpgsql("Host=dbuser;Port=5432;Database=service;Username=postgres;Password=1234"));
            builder.Services.AddScoped<IRep,Repository>();
            builder.Services.AddScoped<IUserInterface,UserServices>();
            builder.Services.AddTransient<IHashPasswordInterface,HashPassword>();
            builder.Services.AddTransient<JWTToken>();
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
                     
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            context.Token = context.Request.Cookies["my_cookies"];
                            return Task.CompletedTask;
                        }
                    };
                });
            var app = builder.Build();
            using (var scope=app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
                db.Database.Migrate();
            }
            // Configure the HTTP request pipeline.
            /*if (app.Environment.IsDevelopment())
            {
            }*/
                app.UseSwagger();
                app.UseSwaggerUI();

           // app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
