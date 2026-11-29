using System.Text.Json;

namespace Elysium.Intelligence.Application.Integration;

public static class IntegrationEventSerializer
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize<T>(T value)
    {
        return JsonSerializer.Serialize(value, Options);
    }

    public static T Deserialize<T>(JsonElement element)
    {
        var value = element.Deserialize<T>(Options);
        if (value is null)
        {
            throw new PermanentIntegrationException("Event payload is required.");
        }

        return value;
    }
}
