using HandsOnLab.BO.Models; 
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HandsOnLab.DAL.Extensions;

public static class DataAccessLayerServiceExtensions
{
    public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services)
    {

        services.AddDbContext<DBProjectContext>(options =>
            options.UseSqlServer(services.BuildServiceProvider()
                .GetRequiredService<IConfiguration>()
                .GetConnectionString("DBProjectMigrationConnectionString"))); 

        services.AddIdentityCore<IdentityUser>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<DBProjectContext>();

 
        services.AddScoped<IDealerCar, DealerCarDAL>();
        services.AddScoped<IVisitor, VisitorDAL>();  
        services.AddScoped<ITestDrive, TestDriveDAL>();
        services.AddScoped<ICar, CarDAL>();
        services.AddScoped<IDealer, DealerDAL>();
        services.AddScoped<IUsman, UsmanDAL>();

        return services;
    }
}
