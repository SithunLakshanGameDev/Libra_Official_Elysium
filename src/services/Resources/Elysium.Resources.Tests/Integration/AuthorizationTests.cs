using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Domain.StockTransactions;
using Elysium.Resources.Tests.Support;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Resources.Tests.Integration;

public sealed class AuthorizationTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task CitizenRole_ReceivesForbidden_WhenRecordingStockTransaction()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"elysium-auth-{Guid.NewGuid():N}.db");
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Resources", $"Data Source={dbPath}");
        });

        var client = factory.CreateClient();
        var userId = Guid.NewGuid();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestJwtTokenFactory.CreateToken(userId, "Citizen"));

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Resources.Infrastructure.Persistence.ResourcesDbContext>();
        await db.Database.EnsureCreatedAsync();
        var inventory = scope.ServiceProvider.GetRequiredService<InventoryService>();

        var item = await inventory.CreateResourceItemAsync(
            new CreateResourceItemRequest("x", "X", "each", "x"));
        var location = await inventory.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest("y", "Y", null, null));

        var response = await client.PostAsJsonAsync(
            "/api/v1/stock-transactions",
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                1,
                "ref",
                "reason"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}