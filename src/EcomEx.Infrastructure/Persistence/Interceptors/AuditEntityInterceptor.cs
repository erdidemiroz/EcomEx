using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EcomEx.Infrastructure.Persistence.Interceptors;

public class AuditEntityInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void UpdateEntities(DbContext? context)
    {
        if (context == null) return;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == "CreatedDate"))
                    entry.Property("CreatedDate").CurrentValue = DateTime.UtcNow;
                
                if (entry.Properties.Any(p => p.Metadata.Name == "IsDeleted"))
                    entry.Property("IsDeleted").CurrentValue = false;
            }

            if (entry.State is EntityState.Modified or EntityState.Added)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == "LastModifiedDate"))
                    entry.Property("LastModifiedDate").CurrentValue = DateTime.UtcNow;
            }
        }
    }
}
