namespace LicensingPortal.Application.Interfaces;

public interface IWebhookDispatcher
{
    Task DispatchAsync(string eventName, object payload, CancellationToken cancellationToken = default);
}
