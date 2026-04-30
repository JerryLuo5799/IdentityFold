using System.Text;
using FastEndpoints;
using IdentityFold.Api.Extensions;
using IdentityFold.Application.Extensions;
using IdentityFold.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddFastEndpoints();
builder.Services.AddAuthorization();

// Performance optimizations
builder.Services.AddPerformanceOptimizations();
builder.Services.AddApiVersioningConfiguration();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddHealthCheckConfiguration();

// Configure JWT Authentication
var secretKey = builder.Configuration["Jwt:SecretKey"] ?? "IdentityFold-Super-Secret-Key-That-Is-Long-Enough-For-HMAC-SHA256";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "IdentityFold";
var audience = builder.Configuration["Jwt:Audience"] ?? "IdentityFold";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure pipeline
app.UsePerformanceOptimizations();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwaggerConfiguration();
app.UseFastEndpoints();
app.MapHealthCheckEndpoints();

app.Run();
