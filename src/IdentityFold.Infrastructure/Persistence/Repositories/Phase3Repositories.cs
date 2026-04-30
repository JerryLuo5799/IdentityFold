using FreeSql;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Domain.Entities;

namespace IdentityFold.Infrastructure.Persistence.Repositories;

public class UserLifecycleRepository : IUserLifecycleRepository
{
    private readonly IFreeSql _freeSql;
    public UserLifecycleRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<UserLifecycle> CreateAsync(UserLifecycle lifecycle, CancellationToken ct = default)
    {
        await _freeSql.Insert(lifecycle).ExecuteAffrowsAsync(ct);
        return lifecycle;
    }

    public async Task<UserLifecycle?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<UserLifecycle>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<UserLifecycle?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _freeSql.Select<UserLifecycle>().Where(x => x.UserId == userId).FirstAsync(ct);

    public async Task UpdateAsync(UserLifecycle lifecycle, CancellationToken ct = default)
        => await _freeSql.Update<UserLifecycle>(lifecycle.Id).SetSource(lifecycle).ExecuteAffrowsAsync(ct);
}

public class ApprovalWorkflowRepository : IApprovalWorkflowRepository
{
    private readonly IFreeSql _freeSql;
    public ApprovalWorkflowRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<ApprovalWorkflow> CreateAsync(ApprovalWorkflow workflow, CancellationToken ct = default)
    {
        await _freeSql.Insert(workflow).ExecuteAffrowsAsync(ct);
        return workflow;
    }

    public async Task<ApprovalWorkflow?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<ApprovalWorkflow>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<List<ApprovalWorkflow>> GetAllAsync(CancellationToken ct = default)
        => await _freeSql.Select<ApprovalWorkflow>().ToListAsync(ct);

    public async Task<List<ApprovalWorkflow>> GetActiveAsync(CancellationToken ct = default)
        => await _freeSql.Select<ApprovalWorkflow>().Where(x => x.IsActive).ToListAsync(ct);

    public async Task UpdateAsync(ApprovalWorkflow workflow, CancellationToken ct = default)
        => await _freeSql.Update<ApprovalWorkflow>(workflow.Id).SetSource(workflow).ExecuteAffrowsAsync(ct);
}

public class ApprovalRequestRepository : IApprovalRequestRepository
{
    private readonly IFreeSql _freeSql;
    public ApprovalRequestRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task<ApprovalRequest> CreateAsync(ApprovalRequest request, CancellationToken ct = default)
    {
        await _freeSql.Insert(request).ExecuteAffrowsAsync(ct);
        return request;
    }

    public async Task<ApprovalRequest?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _freeSql.Select<ApprovalRequest>().Where(x => x.Id == id).FirstAsync(ct);

    public async Task<(List<ApprovalRequest> Requests, int Total)> GetPagedAsync(int page, int pageSize, Guid? requesterId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _freeSql.Select<ApprovalRequest>();
        if (requesterId.HasValue) query = query.Where(x => x.RequesterId == requesterId.Value);
        if (!string.IsNullOrEmpty(status)) query = query.Where(x => x.Status == status);

        var total = (int)await query.CountAsync(ct);
        var requests = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (requests, total);
    }

    public async Task<(List<ApprovalRequest> Requests, int Total)> GetPendingByApproverAsync(Guid approverId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _freeSql.Select<ApprovalRequest>().Where(x => x.Status == "Pending" && x.CurrentApproverId == approverId.ToString());
        var total = (int)await query.CountAsync(ct);
        var requests = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (requests, total);
    }

    public async Task UpdateAsync(ApprovalRequest request, CancellationToken ct = default)
        => await _freeSql.Update<ApprovalRequest>(request.Id).SetSource(request).ExecuteAffrowsAsync(ct);
}

public class ApprovalHistoryRepository : IApprovalHistoryRepository
{
    private readonly IFreeSql _freeSql;
    public ApprovalHistoryRepository(IFreeSql freeSql) => _freeSql = freeSql;

    public async Task CreateAsync(ApprovalHistory history, CancellationToken ct = default)
        => await _freeSql.Insert(history).ExecuteAffrowsAsync(ct);

    public async Task<List<ApprovalHistory>> GetByApprovalRequestIdAsync(Guid approvalRequestId, CancellationToken ct = default)
        => await _freeSql.Select<ApprovalHistory>().Where(x => x.ApprovalRequestId == approvalRequestId).OrderBy(x => x.CreatedAt).ToListAsync(ct);
}
