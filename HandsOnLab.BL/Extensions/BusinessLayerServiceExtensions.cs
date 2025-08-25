using HandsOnLab.BL;
using HandsOnLab.BL.Helpers;
using HandsOnLab.BL.Profiles;
using HandsOnLab.DAL;
using HandsOnLab.DAL.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace HandsOnLab.BL.Extensions;

public static class BusinessLayerServiceExtensions
{
    public static IServiceCollection AddBusinessLayerServices(this IServiceCollection services)
    {
        services.AddDataAccessLayerServices();

        //add jwt token
        var appSettingsSection = services.BuildServiceProvider()
            .GetRequiredService<IConfiguration>()
            .GetSection("AppSettings");
        services.Configure<AppSettings>(appSettingsSection);
        var appSettings = appSettingsSection.Get<AppSettings>();
        if (string.IsNullOrEmpty(appSettings?.Secret))
        {
            throw new ArgumentNullException(nameof(appSettings.Secret), "AppSettings Secret cannot be null or empty");
        }
        var key = Encoding.ASCII.GetBytes(appSettings.Secret);
        if (key.Length == 0)
        {
            throw new ArgumentException("AppSettings Secret must be a valid non-empty string", nameof(appSettings.Secret));
        }
        services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });



        //add automapper
        services.AddAutoMapper(cfg => cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzg1NDU2MDAwIiwiaWF0IjoiMTc1Mzk1Mzk4MCIsImFjY291bnRfaWQiOiIwMTk4NWZjYmE4ZjU3MDM0ODA1ZDFlYmQ2ZmJlN2UwMyIsImN1c3RvbWVyX2lkIjoiY3RtXzAxazFmd3R3NWZmcTNlc2RuNmRhcjRzMjA5Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.bDTW1it1GIU0zNzzcBH2LxdHLG9n2J-TjfYaP5YoppAQLidvsN-tjEKnahw2xLpV0Ppcrhcz_DbLQ7iVKzqFTMSJEvRHCeGyosl2wEx0fccyQ5X6LQ7Kp6OiwQcQIaWS2wVYcSFCxVwvbRSxHF-8EctAw9IA5EE7Djc-juJd1Eusg1XZGBVj1lHbCcGKi8AcsXYsKsbTDr1yBLhnaz-AIa0t-UkBwUmXfVFfuSJkAaSlK4mLiq5fU0I7M95G5aEAl4Fnr4VFM60_KwRkcPIOBcWmdX7-XEuKRG74RExOPOvtr0oRZ7nmtVCAU7FMEHOWvB5390diKAUSTo8N83rHdQ",
        typeof(BusinessLayerServiceExtensions));

        services.AddScoped<IDealerCarBL, DealerCarBL>();
        services.AddScoped<IVisitorBL, VisitorBL>();
        services.AddScoped<ITestDriveBL, TestDriveBL>();
        services.AddScoped<IDealerBL, DealerBL>();
        services.AddScoped<ICarBL, CarBL>();
        services.AddScoped<IUsmanBL, UsmanBL>();

        return services;
    }
}
