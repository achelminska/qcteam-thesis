using Microsoft.EntityFrameworkCore;
using QCteam.Infrastructure;
using QCteam.Infrastructure.Security;
using QCteam.Modules.Identity.Security;
using Microsoft.IdentityModel.Tokens;
using QCteam.Modules.Identity.Features;
using QCteam.Modules.Identity.Features.Login;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using QCteam.SharedKernel;
using QCteam.Modules.Catalog.Features.Suppliers;
using QCteam.Modules.Catalog.Features.Categories;
using QCteam.Modules.Catalog.Features.Suppliers.CreateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.GetSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.ListSuppliers;
using QCteam.Modules.Catalog.Features.Suppliers.UpdateSupplier;
using QCteam.Modules.Catalog.Features.Suppliers.DeleteSupplier;
using QCteam.Modules.Catalog.Features.Categories.CreateCategory;
using QCteam.Modules.Catalog.Features.Categories.GetCategory;
using QCteam.Modules.Catalog.Features.Categories.ListCategories;
using QCteam.Modules.Catalog.Features.Categories.UpdateCategory;
using QCteam.Modules.Catalog.Features.Categories.DeleteCategory;
using QCteam.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

// Catalog
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<CreateSupplierHandler>();
builder.Services.AddScoped<GetSupplierHandler>();
builder.Services.AddScoped<ListSuppliersHandler>();
builder.Services.AddScoped<UpdateSupplierHandler>();
builder.Services.AddScoped<DeleteSupplierHandler>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<CreateCategoryHandler>();
builder.Services.AddScoped<GetCategoryHandler>();
builder.Services.AddScoped<ListCategoriesHandler>();
builder.Services.AddScoped<UpdateCategoryHandler>();
builder.Services.AddScoped<DeleteCategoryHandler>();

// Identity
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<LoginHandler>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key musi mieć min. 32 znaki (user-secrets).");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = jwt.Issuer,
            ValidateAudience = true, ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(CreateSupplierEndpoint).Assembly)
    .AddApplicationPart(typeof(LoginEndpoint).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Wklej sam token (bez słowa Bearer)."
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

    options.TagActionsBy(api =>
    {
        var segment = (api.RelativePath ?? "").Split('/').ElementAtOrDefault(1) ?? "Other";
        return new[] { char.ToUpper(segment[0]) + segment[1..] };
    });
});

var app = builder.Build();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    await DevelopmentSeeder.SeedAsync(app.Services, app.Configuration["Seed:AdminPassword"]);
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();