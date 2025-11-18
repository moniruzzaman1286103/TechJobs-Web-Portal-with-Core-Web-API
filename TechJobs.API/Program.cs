using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TechJobs.Application.Interfaces;
using TechJobs.Infrastructure.Data;
using TechJobs.Infrastructure.Services;
using TechJobs.Infrastructure.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TechJobsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TechJobsCS")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
       options.TokenValidationParameters = new TokenValidationParameters
       {
          ValidateIssuer = true,
          ValidIssuer = builder.Configuration["jwtSettings:Issuer"],
          ValidateAudience = true,
          ValidAudience = builder.Configuration["jwtSettings:Audience"],
          ValidateLifetime = true,
          IssuerSigningKey = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(builder.Configuration["jwtSettings:Key"]!)),
          ValidateIssuerSigningKey = true
       };
    });

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();


builder.Services.AddAuthorization();

builder.Services.AddControllers()
               .AddJsonOptions(options =>
               {
                  options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
               });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
