namespace IdentityFold.Domain.Entities;

public class WebhookLog
{
    public Guid Id { get; private set; }
    public Guid WebhookConfigurationId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public int StatusCode { get; private set; }
    public string? Response { get; private set; }
    public bool IsSuccess { get; private set; }
    public DateTime SentAt { get; private set; }

    private WebhookLog() { }

    public static WebhookLog Create(
        Guid webhookConfigurationId,
        string eventType,
        string payload,
        int statusCode,
        string? response,
        bool isSuccess)
    {
        return new WebhookLog
        {
            Id = Guid.NewGuid(),
            WebhookConfigurationId = webhookConfigurationId,
            EventType = eventType,
            Payload = payload,
            StatusCode = statusCode,
            Response = response,
            IsSuccess = isSuccess,
            SentAt = DateTime.UtcNow
        };
    }
}
