using Dapper;
using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.DataAccess.Oracle;
using IT_Hardware_Inventory_Management_System.Services;
using IT_Hardware_Inventory_Management_System.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
//builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.OrderActionsBy(api =>
        api.ActionDescriptor.RouteValues["controller"] == "Login"
            ? "0"
            : api.ActionDescriptor.RouteValues["controller"]);
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EFU IT Hardware Inventory Management API",
        Version = "v1",
        Description = "Backend API for managing IT hardware assets: setup/master data, " +
                       "asset creation, allocation, revocation, expiration, and lifecycle reporting. " +
                       "Built on Oracle DB (PL/SQL packages) + Dapper.",
        Contact = new OpenApiContact
        {
            Name = "IT Department - Hardware Management Division",
            Email = "shahzad.sundrani@efuinsurance.com"
        }
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

});




builder.Services.AddEndpointsApiExplorer();

builder.Services.AddScoped<OracleConnectionFactory>();
builder.Services.AddScoped<AssetTypeRepository>();
builder.Services.AddScoped<AssetTypeService>();
builder.Services.AddScoped<AssetMakeRepository>();
builder.Services.AddScoped<AssetMakeService>();
builder.Services.AddScoped<MotherboardRepository>();
builder.Services.AddScoped<MotherboardService>();
builder.Services.AddScoped<MemoryRepository>();
builder.Services.AddScoped<MemoryService>();
builder.Services.AddScoped<StorageRepository>();
builder.Services.AddScoped<StorageService>();
builder.Services.AddScoped<OperatingSystemRepository>();
builder.Services.AddScoped<OperatingSystemService>();
builder.Services.AddScoped<VendorSupplierRepository>();
builder.Services.AddScoped<VendorSupplierService>();
builder.Services.AddScoped<ProvinceRepository>();
builder.Services.AddScoped<ProvinceService>();
builder.Services.AddScoped<CityRepository>();
builder.Services.AddScoped<CityService>();
builder.Services.AddScoped<LocationRepository>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<DepartmentRepository>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<OfficeRepository>();
builder.Services.AddScoped<OfficeService>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<AssetLifecyclePolicyRepository>();
builder.Services.AddScoped<AssetLifecyclePolicyService>();
builder.Services.AddScoped<NewAssetRepository>();
builder.Services.AddScoped<NewAssetService>();
builder.Services.AddScoped<AssetAllocationRepository>();
builder.Services.AddScoped<AssetAllocationService>();
builder.Services.AddScoped<AssetRevocationRepository>();
builder.Services.AddScoped<AssetRevocationService>();
builder.Services.AddScoped<AssetExpirationRepository>();
builder.Services.AddScoped<AssetExpirationService>();
builder.Services.AddScoped<AssetReportRepository>();
builder.Services.AddScoped<AssetReportService>();
builder.Services.AddScoped<AuthService>();

// CORS (React frontend access)
builder.Services.AddCors(options =>
{
    options.AddPolicy("", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// JWT Authentication
//////////////////////
var jwtSettings = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            // Skip the default response
            context.HandleResponse();

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = 401,
                Message = "You are not authorized. Please provide a valid JWT token."
            });
        }
    };
});
/*
// Optional: enforce JWT globally
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});
*/

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
