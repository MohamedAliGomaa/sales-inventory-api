using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SalesInventory.Application;
using SalesInventory.Infrastructure;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Services
// ---------------------------------------------------------------------------

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Send enums as readable text ("Sale") instead of numbers (2) in the JSON.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// The two layers register their own services. Program.cs stays short on purpose.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Swagger: the page you open at /swagger to read and try the API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sales & Inventory API",
        Version = "v1",
        Description = "API لإدارة المخزون والمبيعات والمشتريات لمحل صغير: منتجات، موردين، عملاء، بيع، شراء، تقارير."
    });

    // Read the /// comments from the controllers and show them in Swagger.
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // The "Authorize" button: paste the token from /api/auth/login here.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter the token you got from POST /api/auth/login. Swagger adds the word 'Bearer' for you."
    });

    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", doc),
            new List<string>()
        }
    });
});

// JWT authentication: every request with a valid token is accepted,
// and the roles inside the token become User.IsInRole("Admin") etc.
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("The 'Jwt' section is missing from appsettings.json.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ---------------------------------------------------------------------------
// 2. The request pipeline (the order of these lines matters)
// ---------------------------------------------------------------------------

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger stays enabled so the project is easy to demo. In a real deployment
// you would wrap this in "if (app.Environment.IsDevelopment())".
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Sales & Inventory API v1");
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// A tiny endpoint to check that the API is alive.
app.MapGet("/health", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }));

// Opening the root of the site sends you to Swagger.
app.MapGet("/", () => Results.Redirect("/swagger"));

// ---------------------------------------------------------------------------
// 3. Create the database, run the migrations and add the seed data, then start
// ---------------------------------------------------------------------------
await app.Services.InitializeDatabaseAsync();

app.Run();

/// <summary>Needed so the integration tests can reference the API assembly later.</summary>
public partial class Program { }
