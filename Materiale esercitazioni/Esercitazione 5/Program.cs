using DotNet1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

//Registra il servizio di tipo DbContext utilizzando la classe DotNet1DBContext
var connstrLocal = builder.Configuration.GetConnectionString("DotNet1DBContext");
builder.Services.AddDbContext<DotNet1DBContext>(options =>
    options.UseSqlServer(connstrLocal));


var app = builder.Build();


app.UseStaticFiles();

app.MapRazorPages();

app.Run();
