using Microsoft.EntityFrameworkCore;
using api.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer(); // 👈 Needed for Swagger
builder.Services.AddSwaggerGen();    
builder.Services.AddControllers();
builder.Services.AddOpenApi(); 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 🧱 Register DbContext and connect to SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{      app.UseSwagger();           // 👈 Serves Swagger JSON
    app.UseSwaggerUI();         
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();