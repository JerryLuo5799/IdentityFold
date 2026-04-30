using FluentValidation;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using IdentityFold.Application.Common.Interfaces;
using MediatR;

namespace IdentityFold.Application.Features.Roles;

public static class CreateRole
{
    public record Command(
        string Name,
        string Code,
        string? Description,
        bool IsGlobal = true,
        Guid? ApplicationId = null
    ) : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly IRoleRepository _roleRepository;

        public Handler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            var exists = await _roleRepository.ExistsByCodeAsync(request.Code, ct);

            if (exists)
                return Result<Guid>.Fail("角色编码已存在");

            var role = Role.Create(request.Name, request.Code, request.Description, request.IsGlobal, request.ApplicationId);

            var id = await _roleRepository.InsertAsync(role, ct);

            return Result<Guid>.Ok(id);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("角色名称不能为空")
                .MaximumLength(50).WithMessage("角色名称不能超过50个字符");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("角色编码不能为空")
                .MaximumLength(50).WithMessage("角色编码不能超过50个字符");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("描述不能超过200个字符");
        }
    }
}
