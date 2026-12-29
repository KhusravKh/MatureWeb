using Microsoft.AspNetCore.Hosting.StaticWebAssets;
using Northwind.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Enable switching environments (Development, Production) during development.
    StaticWebAssetsLoader.UseStaticWebAssets(
        builder.Environment, builder.Configuration);

// Add services to the container.

builder.AddIdentityDatabase();

builder.Services.AddControllersWithViews();

builder.AddNorthwindDatabase();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

app.Run();