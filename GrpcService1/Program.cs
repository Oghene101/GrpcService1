using System.IO.Compression;
using Auth;
using GrpcService1.Interceptors;
using GrpcService1.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
    }));

builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<ServerLoggerInterceptor>();
    options.ResponseCompressionAlgorithm = "gzip";
    options.ResponseCompressionLevel = CompressionLevel.SmallestSize;
    // options.CompressionProviders =
    // [
    //     new GzipCompressionProvider(CompressionLevel.SmallestSize),
    // ];
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = JwtHelper.SecurityKey
        });

// builder.Services.AddAuthorizationBuilder()
//     .SetFallbackPolicy(new AuthorizationPolicyBuilder()
//         .RequireAuthenticatedUser()
//         .Build())
//     .AddPolicy(JwtBearerDefaults.AuthenticationScheme, policy =>
//     {
//         policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
//         policy.RequireRole("Admin");
//     });

builder.Services.AddGrpcReflection();
builder.Services.AddGrpcHealthChecks().AddCheck("my cool service", () => HealthCheckResult.Healthy(), ["grpc", "live"]);

var app = builder.Build();

app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGrpcService<FirstService>();
app.MapGrpcHealthChecksService();
app.MapGrpcReflectionService();
app.UseGrpcWeb(new GrpcWebOptions { DefaultEnabled = true });

app.MapGet("/",
    () =>
        "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();

public sealed class ApiEntryPoint
{
}