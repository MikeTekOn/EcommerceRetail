using EcommerceRetail;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.


//Create connection so Mysql Server
string mySQLConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppContextDb>(options =>
{
    options.UseMySql(mySQLConnection, ServerVersion.AutoDetect(mySQLConnection));
});

builder.Services.AddControllers();

var app = builder.Build();



app.UseHttpsRedirection();
app.MapControllers();

app.Run();

