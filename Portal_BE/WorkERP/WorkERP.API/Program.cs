using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using WorkERP.API.Authorization;
using WorkERP.Application;
using WorkERP.Application.Interfaces;
using WorkERP.Infrastructure;
using WorkERP.Infrastructure.Data.Seed;
using WorkERP.Shared.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Adds the "Authorize" button to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the access token"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddApplication();
builder.Services.AddSingleton(new AppClock(builder.Configuration["App:TimeZone"] ?? "Asia/Kolkata"));    // decides what "today" is
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();    // who is making the request
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthorization(options =>
{
    options.AddAccessPolicies();
    options.AddPermissionPolicies();
});

// Errors are returned in one format, without internal details
builder.Services.AddProblemDetails();

// Limits per minute from one IP address. Refresh has its own: it runs on every page load.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    static void PerIp(RateLimiterOptions limiter, string name, int permits) =>
        limiter.AddPolicy(name, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permits, Window = TimeSpan.FromMinutes(1) }));

    PerIp(options, "auth", 10);       // login and change password: stops password guessing
    PerIp(options, "refresh", 60);
});

// Behind a proxy every request seems to come from the proxy. Read the real address from
// X-Forwarded-For. By default only a proxy on this same computer is trusted.
builder.Services.Configure<ForwardedHeadersOptions>(options => options.ForwardedHeaders = ForwardedHeaders.XForwardedFor);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseForwardedHeaders();

// First, so it catches errors from everything below
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthentication();    // who are you?
app.UseAuthorization();     // are you allowed?

app.MapControllers();

// Creates the first admin if none exists
await app.Services.SeedAdminAsync();

app.Run();
