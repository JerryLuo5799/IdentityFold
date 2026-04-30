using FastEndpoints;
using IdentityFold.Application.Features.Users;
using MediatR;

namespace IdentityFold.Api.Endpoints.v1.Users;

public class BatchImportUsersEndpoint : Endpoint<BatchImportUsersRequest, BatchImportUsersResponse>
{
    private readonly IMediator _mediator;

    public BatchImportUsersEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/users/batch-import");
        AllowAnonymous();
        AllowFileUploads();
    }

    public override async Task HandleAsync(BatchImportUsersRequest req, CancellationToken ct)
    {
        if (req.File == null || req.File.Length == 0)
        {
            AddError("请上传文件");
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        using var stream = req.File.OpenReadStream();
        var command = new BatchImportUsers.Command(stream, req.File.FileName);

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            AddError(result.Error!);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await Send.OkAsync(new BatchImportUsersResponse
        {
            TotalRows = result.Value!.TotalRows,
            SuccessCount = result.Value.SuccessCount,
            FailureCount = result.Value.FailureCount,
            Errors = result.Value.Errors
        }, ct);
    }
}

public class BatchImportUsersRequest
{
    public IFormFile File { get; set; } = null!;
}

public class BatchImportUsersResponse
{
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> Errors { get; set; } = new();
}
