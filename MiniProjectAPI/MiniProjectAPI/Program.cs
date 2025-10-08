using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using ArtsyHubAPI.Utils;
using Microsoft.AspNetCore.Cors.Infrastructure;
using ArtsyHubAPI.Data;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


Secrecy.ConnectionString = builder.Configuration.GetConnectionString("Host");

if (Secrecy.ConnectionString != null)
{
    builder.Services.AddMySQLServer<ProjectDataContext>(Secrecy.ConnectionString);
}


IConfiguration configuration = builder.Configuration.GetSection("Jwt");

builder.Services.AddSwaggerGen();

builder.Services.Configure<FtpSettings>(builder.Configuration.GetSection("FtpSettings"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(bearerToken =>
    {
        bearerToken.SaveToken = true;
        bearerToken.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true, //only for development
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration.GetSection("Jwt").GetSection("Issuer").Value,
            ValidAudience = builder.Configuration.GetSection("Jwt").GetSection("Audience").Value,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("Jwt").GetSection("Secret").Value!))
        };
        //To allow self-signed certs from NextJS front-end
        bearerToken.RequireHttpsMetadata = false;
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(setupAction =>
{
    setupAction.AddPolicy(name: "origin", policy =>
    {
        policy.WithOrigins()
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();



app.UseAuthentication();


app.UseAuthorization();

app.UseCors();

app.MapControllers();

app.Run();
