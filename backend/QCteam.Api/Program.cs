using Microsoft.EntityFrameworkCore;
using QCteam.Infrastructure;
using QCteam.Infrastructure.Security;
using QCteam.Modules.Identity.Security;
using QCteam.SharedKernel;
using QCteam.Modules.Catalog.Features;
using QCteam.Modules.Catalog.Features.CreateSupplier;
using QCteam.Modules.Catalog.Features.GetSupplier;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

// Catalog
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<CreateSupplierHandler>();
builder.Services.AddScoped<GetSupplierHandler>();

// Identity
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(CreateSupplierEndpoint).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await DevelopmentSeeder.SeedAsync(app.Services, app.Configuration["Seed:AdminPassword"]);
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();