using EcommerceRetail;
using EcommerceRetail.AutoMapper;
using Microsoft.EntityFrameworkCore;

// Builder Area
var builder = WebApplication.CreateBuilder(args);

//Create connection so Mysql Server
string mySQLConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppContextDb>(options =>
{
    options.UseMySql(mySQLConnection, ServerVersion.AutoDetect(mySQLConnection));
});


// This area will do a Dependency Injection (DI)
builder.Services.AddScoped<AppContextDb>();

builder.Services.AddAutoMapper(typeof(Mapping));
builder.Services.AddControllers();

// App area
var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

