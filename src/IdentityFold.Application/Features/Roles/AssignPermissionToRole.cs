using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Roles;

public static class AssignPermissionToRole
{
    public record Command(
        Guid RoleId,
        Guid PermissionId
    ) : IRequest<Result>;

    public class Handler : IRequestHandler<Command, Result>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPermissionRepository _permissionRepository;

        public Handler(
            IRolePermissionRepository rolePermissionRepository,
            IRoleRepository roleRepository,
            IPermissionRepository permissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _roleRepository = roleRepository;
            _permissionRepository = permissionRepository;
        }

        public async Task<Result> Handle(Command request, CancellationToken ct)
        {
            var role = await _roleRepository.GetByIdAsync(request.RoleId, ct);
            if (role == null)
                return Result.Fail("角色不存在");

            var permission = await _permissionRepository.GetByIdAsync(request.PermissionId, ct);
            if (permission == null)
                return Result.Fail("权限不存在");

            var existingAssignment = (await _rolePermissionRepository.GetByRoleIdAsync(request.RoleId, ct))
                .FirstOrDefault(rp => rp.PermissionId == request.PermissionId);

            if (existingAssignment != null)
                return Result.Fail("角色已拥有该权限");

            var rolePermission = RolePermission.Create(request.RoleId, request.PermissionId);
            await _rolePermissionRepository.CreateAsync(rolePermission, ct);

            return Result.Ok();
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("角色ID不能为空");

            RuleFor(x => x.PermissionId)
                .NotEmpty().WithMessage("权限ID不能为空");
        }
    }
}
