using Inventory.API.Middleware;
using Inventory.Application.Interfaces;
using Inventory.Application.Orders.Commands;
using Inventory.Application.Products.Commands;
using Inventory.Application.Products.Queries;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();  // Necesario para los controladores API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();   // Para documentación API

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductQueryRepository, ProductQueryRepository>();

// Services
builder.Services.AddScoped<IAuditService, AuditService>();

// Product Commands & Queries
builder.Services.AddScoped<CreateProductCommand>();
builder.Services.AddScoped<UpdateProductCommand>();
builder.Services.AddScoped<GetProductsByStatusQuery>();

// Order Commands
builder.Services.AddScoped<CreateOrderCommand>();
builder.Services.AddScoped<UpdateOrderStatusCommand>();
builder.Services.AddScoped<UpdateOrderPriceCommand>();

var app = builder.Build();

// Auto-migración en desarrollo
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();        // 
    app.UseSwaggerUI();      // 
}

app.UseExceptionMiddleware();   // Tu middleware personalizado
app.UseAuthorization();
app.MapControllers();          // Mapea los controladores API

app.Run();
