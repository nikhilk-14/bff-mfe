using Duende.Bff.Yarp;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using MyMFEApp1.Server.Config;
using System.Net.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
                options.AddDefaultPolicy(builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// Allow invalid certificates if local
var handler = new SocketsHttpHandler()
{
    SslOptions = new SslClientAuthenticationOptions
    {
        RemoteCertificateValidationCallback = delegate { return true; }
    }
};

builder.Services
    .AddReverseProxy()
    .AddTransforms<AccessTokenTransformProvider>()
    .ConfigureHttpClient((context, socHandler) =>
    {
        socHandler = handler;
    })
    .AddBffExtensions()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add services to the container.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.All;
});

builder.Services.AddMyAPIAuth(builder.Configuration);

// Register BFF services and configure the BFF middleware
builder.Services.AddMyAPIBff();

builder.Services
    .AddAuthorization();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();
app.UseRouting();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication()
    .UseBff()
    .UseAuthorization();

app.MapBffManagementEndpoints();

app.MapBffReverseProxy();

//app.MapRemoteBffApiEndpoint("/api/Product", "https://localhost:7077/api/Product")
//    .RequireAccessToken(TokenType.User)
//    .SkipAntiforgery();

app.MapReverseProxy();


app.MapControllers()
    .RequireAuthorization()
    .AsBffApiEndpoint();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
