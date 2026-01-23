using EcomEx.Application.Abstracts.Repositories;
using EcomEx.Infrastructure.Persistence;
using EcomEx.Infrastructure.Persistence.Repositories;
using EcomEx.Shared.Infrastructure.UnitOfWork;
using EcomEx.Application.Common.Interfaces;
using EcomEx.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcomEx.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<AuditEntityInterceptor>();
            options.AddInterceptors(interceptor);
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IProductRepository, ProductRepository>();
        
        services.AddStackExchangeRedisCache(options => {
            options.Configuration = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        });
        
        services.AddSingleton<ICacheService, Caching.RedisCacheService>();

        return services;
    }
}