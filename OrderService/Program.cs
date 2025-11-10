using Microsoft.EntityFrameworkCore;
using OrderService.Models;
using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

// ? Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ? OpenAPI JSON Support (optional)
//builder.Services.AddOpenApi();

// ? MySQL connection
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 39))
    )
);

builder.Services.AddTransient<IOrderservice, OrderService.Services.OrdersService>();

// ? CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ? Swagger / OpenAPI UI in Dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    //app.MapOpenApi(); // optional (if you still want /openapi.json)
}

app.UseCors("AllowAngularDev");
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "? Order Service running — use /swagger for UI");

app.Run();
