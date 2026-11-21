namespace Elysium.Assistance.Application.Common;

public interface IIntegrationEventSerializer
{
    string Serialize<TEvent>(
        TEvent integrationEvent);
}