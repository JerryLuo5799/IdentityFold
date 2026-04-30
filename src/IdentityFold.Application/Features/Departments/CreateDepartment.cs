using FluentValidation;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using IdentityFold.Application.Common.Interfaces;
using MediatR;

namespace IdentityFold.Application.Features.Departments;

public static class CreateDepartment
{
    public record Command(
        string Name,
        string Code,
        Guid? ParentId = null
    ) : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly IDepartmentRepository _departmentRepository;

        public Handler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            var exists = await _departmentRepository.ExistsByCodeAsync(request.Code, ct);

            if (exists)
                return Result<Guid>.Fail("部门编码已存在");

            var department = Department.Create(request.Name, request.Code, request.ParentId);

            var id = await _departmentRepository.InsertAsync(department, ct);

            return Result<Guid>.Ok(id);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("部门名称不能为空")
                .MaximumLength(100).WithMessage("部门名称不能超过100个字符");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("部门编码不能为空")
                .MaximumLength(100).WithMessage("部门编码不能超过100个字符");
        }
    }
}
