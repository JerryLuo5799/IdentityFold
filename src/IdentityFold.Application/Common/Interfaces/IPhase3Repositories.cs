using IdentityFold.Domain.Entities;

namespace IdentityFold.Application.Common.Interfaces;

public interface IUserLifecycleRepository
{
    Task<UserLifecycle> CreateAsync(UserLifecycle lifecycle, CancellationToken ct = default);
    Task<UserLifecycle?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserLifecycle?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(UserLifecycle lifecycle, CancellationToken ct = default);
}

public interface IApprovalWorkflowRepository
{
    Task<ApprovalWorkflow> CreateAsync(ApprovalWorkflow workflow, CancellationToken ct = default);
    Task<ApprovalWorkflow?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<ApprovalWorkflow>> GetAllAsync(CancellationToken ct = default);
    Task<List<ApprovalWorkflow>> GetActiveAsync(CancellationToken ct = default);
    Task UpdateAsync(ApprovalWorkflow workflow, CancellationToken ct = default);
}

public interface IApprovalRequestRepository
{
    Task<ApprovalRequest> CreateAsync(ApprovalRequest request, CancellationToken ct = default);
    Task<ApprovalRequest?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<ApprovalRequest> Requests, int Total)> GetPagedAsync(int page, int pageSize, Guid? requesterId = null, string? status = null, CancellationToken ct = default);
    Task<(List<ApprovalRequest> Requests, int Total)> GetPendingByApproverAsync(Guid approverId, int page, int pageSize, CancellationToken ct = default);
    Task UpdateAsync(ApprovalRequest request, CancellationToken ct = default);
}

public interface IApprovalHistoryRepository
{
    Task CreateAsync(ApprovalHistory history, CancellationToken ct = default);
    Task<List<ApprovalHistory>> GetByApprovalRequestIdAsync(Guid approvalRequestId, CancellationToken ct = default);
}
