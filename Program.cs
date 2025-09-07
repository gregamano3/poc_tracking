using Microsoft.OpenApi.Models;
using poc_tracking.DependencyInjection;
using poc_tracking.Models.Configuration;
using poc_tracking.Middleware;
using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Trucking Tracking API",
        Version = "v1",
        Description = "API for managing trucking operations, drivers, orders, and location tracking",
        Contact = new OpenApiContact
        {
            Name = "Trucking Tracking Team",
            Email = "support@truckingtracking.com"
        }
    });

    // Include XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    // Add JWT Bearer authentication
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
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

// Add Application Services (Entity Framework, Repositories, Services)
builder.Services.AddApplicationServices(builder.Configuration);

// Configure Clerk settings
builder.Services.Configure<ClerkConfiguration>(
    builder.Configuration.GetSection(ClerkConfiguration.SectionName));

// Add Clerk authentication
var clerkConfig = builder.Configuration.GetSection(ClerkConfiguration.SectionName).Get<ClerkConfiguration>();
if (clerkConfig != null && !string.IsNullOrEmpty(clerkConfig.SecretKey))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority = $"https://{clerkConfig.ApplicationId}.accounts.dev";
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = false, // Clerk doesn't use audience validation
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = $"https://{clerkConfig.ApplicationId}.accounts.dev",
                ClockSkew = TimeSpan.Zero
            };
            
            // For Clerk, we need to fetch the public keys from their JWKS endpoint
            options.Configuration = new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectConfiguration
            {
                Issuer = $"https://{clerkConfig.ApplicationId}.accounts.dev",
                JwksUri = $"https://{clerkConfig.ApplicationId}.accounts.dev/.well-known/jwks.json"
            };
        });
}

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Trucking Tracking API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Add tenant middleware after authentication
app.UseMiddleware<TenantMiddleware>();

app.MapControllers();

app.Run();
