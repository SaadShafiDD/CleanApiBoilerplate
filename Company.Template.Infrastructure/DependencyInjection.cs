
using Company.Template.Application.Interfaces;
using Company.Template.Infrastructure.Persistence;
using Company.Template.Infrastructure.Services;
using Company.Template.Infrastructure.Servives;
using Company.Template.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Company.Template.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // ---------- DATABASE ----------
            var dbProvider = config["Database:Provider"];
            var connString = config["Database:ConnectionString"];

            if (dbProvider == "SqlServer")
                services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connString));
            else if (dbProvider == "MySQL")
                services.AddDbContext<AppDbContext>(options => options.UseMySql(connString, ServerVersion.AutoDetect(connString)));

            services.AddScoped<IAppDbContext>(provider => provider.GetService<AppDbContext>()!);

            // ---------- EMAIL ----------
            var emailProvider = config["Email:Provider"];
            if (emailProvider == "SMTP")
                services.AddScoped<IEmailService, SmtpEmailService>();
            else
                services.AddScoped<IEmailService, SendGridEmailService>();

            // ---------- AUTH ----------
            services.AddScoped<IAuthService, JwtAuthService>();

            // ---------- PASSWORD HASHING ----------
            services.AddScoped<IPasswordService, PasswordService>();

            // ---------- LOGGING ----------
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .CreateLogger();
            services.AddSingleton(Log.Logger);

            // ---------- STORAGE ----------
            services.AddScoped<FileStorageService>();
            services.AddScoped<BlobStorageService>();
            services.AddScoped<S3StorageService>();

            services.AddScoped<IStorageService>(sp =>
                StorageFactory.Create(sp, config));

            return services;
        }
    }
}