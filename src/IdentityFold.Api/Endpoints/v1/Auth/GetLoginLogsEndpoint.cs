using FastEndpoints;
using IdentityFold.Application.Common.Interfaces;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Auth;

public class GetLoginLogsEndpoint : Endpoint<GetLoginLogsRequest, GetLoginLogsResponse>
{
    private readonly ILoginLogRepository _loginLogRepository;

    public GetLoginLogsEndpoint(ILoginLogRepository loginLogRepository)
    {
        _loginLogRepository = loginLogRepository;
    }

    public override void Configure()
    {
        Get("/api/v1/auth/login-logs");
        AllowAnonymous(); // TODO: Require authentication
    }

    public override async Task HandleAsync(GetLoginLogsRequest req, CancellationToken ct)
    {
        var (logs, total) = await _loginLogRepository.GetPagedAsync(
            req.Page,
            req.PageSize,
            req.UserId,
            ct);

        await Send.OkAsync(new GetLoginLogsResponse
        {
            Items = logs.Select(l => new LoginLogDto
            {
                Id = l.Id,
                UserId = l.UserId,
                Email = l.Email,
                IpAddress = l.IpAddress,
                UserAgent = l.UserAgent,
                IsSuccess = l.IsSuccess,
                FailureReason = l.FailureReason,
                LoginTime = l.LoginTime
            }).ToList(),
            Total = total,
            Page = req.Page,
            PageSize = req.PageSize
        }, ct);
    }
}

public class GetLoginLogsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? UserId { get; set; }
}

public class GetLoginLogsResponse
{
    public List<LoginLogDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class LoginLogDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string? UserAgent { get; set; }
    public bool IsSuccess { get; set; }
    public string? FailureReason { get; set; }
    public DateTime LoginTime { get; set; }
}
