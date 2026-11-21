using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Elysium.Intelligence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Elysium.Intelligence.Tests.Persistence;

public sealed class RowVersionModelTests
{
    [Theory]
    [InlineData(typeof(Recommendation))]
    [InlineData(typeof(HumanReview))]
    [InlineData(typeof(NotificationAttempt))]
    [InlineData(typeof(AuditRecord))]
    public void RowVersion_IsConfiguredAsConcurrencyToken(Type entityType)
    {
        var model = CreateModel();

        var entity = model.FindEntityType(entityType)
            ?? throw new InvalidOperationException($"Entity type {entityType.Name} was not found.");

        var rowVersion = entity.FindProperty(nameof(Recommendation.RowVersion))
            ?? throw new InvalidOperationException("RowVersion property was not found.");

        Assert.True(rowVersion.IsConcurrencyToken);
    }

    private static IModel CreateModel()
    {
        var options = new DbContextOptionsBuilder<IntelligenceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new IntelligenceDbContext(options);
        return context.Model;
    }
}
