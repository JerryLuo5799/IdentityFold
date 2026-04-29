using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class ListUsersEndpoint : Endpoint<ListUsersRequest, ListUsersResponse>
{
    private readonly IMediator _mediator;

    public ListUsersEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ListUsersRequest req, CancellationToken ct)
    {
        var query = new ListUsers.Query(
            req.Page,
            req.PageSize,
            req.Keyword
        );

        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new ListUsersResponse
        {
            Items = result.Value!.Items.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                Status = u.Status,
                CreatedAt = u.CreatedAt
            }).ToList(),
            Total = result.Value.Total,
            Page = result.Value.Page,
            PageSize = result.Value.PageSize
        }, ct);
    }
}

public class ListUsersRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Keyword { get; set; }
}

public class ListUsersResponse
{
    public List<UserDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
