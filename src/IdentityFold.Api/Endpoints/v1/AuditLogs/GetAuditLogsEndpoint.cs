using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;

namespace IdentityFold.Api.Endpoints.v1.AuditLogs;

public class GetAuditLogsEndpoint : Endpoint<GetAuditLogsRequest, GetAuditLogsResponse>
{
    private readonly IAuditLogRepository _repository;
    public GetAuditLogsEndpoint(IAuditLogRepository repository) => _repository = repository;

    public override void Configure()
    {
        Get("/api/v1/audit-logs");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAuditLogsRequest req, CancellationToken ct)
    {
        var (logs, total) = await _repository.GetPagedAsync(req.Page, req.PageSize, req.UserId, req.Action, ct);

        await Send.OkAsync(new GetAuditLogsResponse
        {
            Items = logs.Select(l => new AuditLogDto
            {
                Id = l.Id,
                UserId = l.UserId,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            }).ToList(),
            Total = total,
            Page = req.Page,
            PageSize = req.PageSize
        }, ct);
    }
}

public class GetAuditLogsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? UserId { get; set; }
    public string? Action { get; set; }
}

public class GetAuditLogsResponse
{
    public List<AuditLogDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class AuditLogDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
