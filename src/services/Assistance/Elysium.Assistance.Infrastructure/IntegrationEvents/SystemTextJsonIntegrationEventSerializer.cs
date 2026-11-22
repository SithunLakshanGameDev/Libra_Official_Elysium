using System.Text.Json;
using System.Text.Json.Serialization;
using Elysium.Assistance.Application.Common;

namespace Elysium.Assistance.Infrastructure.IntegrationEvents;

public sealed class SystemTextJsonIntegrationEventSerializer
    : IIntegrationEventSerializer
{
    private static readonly JsonSerializerOptions
        SerializerOptions = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition =
                JsonIgnoreCondition.WhenWritingNull
        };

    public string Serialize<TEvent>(
        TEvent integrationEvent)
    {
        ArgumentNullException.ThrowIfNull(
            integrationEvent);

        return JsonSerializer.Serialize(
            integrationEvent,
            SerializerOptions);
    }
}