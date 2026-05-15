using Microsoft.EntityFrameworkCore;
using AirTaskerClone_API.Data;
using AirTaskerClone_API.Interfaces;
using AirTaskerClone_API.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnectionString");

// ── EF Core — used by CategoryService only ───────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));
builder.Services.AddScoped<CategoryService>();

// ── Dapper — used by ProductService only ─────────────────────────────────────
builder.Services.AddScoped<IDapperService, DapperService>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();