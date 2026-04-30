using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Departments;

public static class GetDepartment
{
    public record Query(Guid Id) : IRequest<Result<DepartmentDto>>;

    public record DepartmentDto(
        Guid Id,
        string Name,
        string Code,
        Guid? ParentId,
        string? ManagerId,
        DateTime CreatedAt
    );

    public class Handler : IRequestHandler<Query, Result<DepartmentDto>>
    {
        private readonly IDepartmentRepository _departmentRepository;

        public Handler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<DepartmentDto>> Handle(Query request, CancellationToken ct)
        {
            var department = await _departmentRepository.GetByIdAsync(request.Id, ct);

            if (department == null)
                return Result<DepartmentDto>.Fail("部门不存在");

            var dto = new DepartmentDto(
                department.Id,
                department.Name,
                department.Code,
                department.ParentId,
                department.ManagerId,
                department.CreatedAt
            );

            return Result<DepartmentDto>.Ok(dto);
        }
    }
}
