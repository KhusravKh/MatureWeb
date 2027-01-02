using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Northwind.EntityModels;
using Northwind.Mvc.Data;

namespace Northwind.Mvc.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static WebApplicationBuilder AddIdentityDatabase(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        
        return builder;
    }
    
    public static WebApplicationBuilder AddNorthwindDatabase(this WebApplicationBuilder builder)
    {
        var northwindConnectionString = builder.Configuration.GetConnectionString("NorthwindConnection") ??
                                        throw new InvalidOperationException("Connection string 'NorthwindConnection' not found.");

        builder.Services.AddDbContext<NorthwindContext>(options =>
            options.UseSqlServer(northwindConnectionString));
        
        return builder;
    }
}