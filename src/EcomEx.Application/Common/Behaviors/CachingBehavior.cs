using EcomEx.Application.Common.Attributes;
using EcomEx.Application.Common.Interfaces;
using MediatR;
using System.Reflection;
using System.Text;

namespace EcomEx.Application.Common.Behaviors;

public class CachingBehavior<TRequest, TResponse>(
    ICacheService cacheService)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var cacheAttribute = typeof(TRequest).GetCustomAttribute<CacheAttribute>();
        if (cacheAttribute == null)
        {
            return await next(cancellationToken);
        }

        var cacheKey = !string.IsNullOrEmpty(cacheAttribute.Key)
            ? GenerateKeyFromTemplate(cacheAttribute.Key, request)
            : GenerateDefaultKey(request);

        var cachedResponse = await cacheService.GetAsync<TResponse>(cacheKey, cancellationToken);
        if (cachedResponse != null)
        {
            return cachedResponse;
        }

        var response = await next();

        await cacheService.SetAsync(
            cacheKey,
            response,
            TimeSpan.FromMinutes(cacheAttribute.DurationInMinutes),
            cancellationToken);

        return response;
    }

    private static string GenerateDefaultKey(TRequest request)
    {
        return $"{typeof(TRequest).Name}_{JsonSerializer(request)}";
    }

    private static string JsonSerializer(object obj)
    {
        // Simple serialization for key generation
        return System.Text.Json.JsonSerializer.Serialize(obj);
    }

    private static string GenerateKeyFromTemplate(string template, TRequest request)
    {
        // Simple logic to replace {PropertyName} with value
        // Use reflection to match properties
        var sb = new StringBuilder(template);
        foreach (var prop in typeof(TRequest).GetProperties())
        {
            var value = prop.GetValue(request)?.ToString() ?? string.Empty;
            sb.Replace($"{{{prop.Name}}}", value);
        }
        return sb.ToString();
    }
}
