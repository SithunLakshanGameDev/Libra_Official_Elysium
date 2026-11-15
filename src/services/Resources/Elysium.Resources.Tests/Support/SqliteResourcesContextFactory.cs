using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Tests.Support;

public sealed class SqliteResourcesContextFactory : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private SqliteResourcesContextFactory(SqliteConnection connection, ResourcesDbContext context)
    {
        _connection = connection;
        Context = context;
    }

    public ResourcesDbContext Context { get; }

    public static async Task<SqliteResourcesContextFactory> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ResourcesDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new ResourcesDbContext(options);
        await context.Database.EnsureCreatedAsync();

        return new SqliteResourcesContextFactory(connection, context);
    }

    public IResourcesDbContext AsInterface() => Context;

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}