using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Roles;

public static class AssignRoleToUser
{
    public record Command(
        Guid UserId,
        Guid RoleId,
        DateTime? ExpiresAt = null
    ) : IRequest<Result>;

    public class Handler : IRequestHandler<Command, Result>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public Handler(
            IUserRoleRepository userRoleRepository,
            IUserRepository userRepository,
            IRoleRepository roleRepository)
        {
            _userRoleRepository = userRoleRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task<Result> Handle(Command request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result.Fail("用户不存在");

            var role = await _roleRepository.GetByIdAsync(request.RoleId, ct);
            if (role == null)
                return Result.Fail("角色不存在");

            var existingAssignment = (await _userRoleRepository.GetByUserIdAsync(request.UserId, ct))
                .FirstOrDefault(ur => ur.RoleId == request.RoleId);

            if (existingAssignment != null && !existingAssignment.IsExpired)
                return Result.Fail("用户已拥有该角色");

            var userRole = UserRole.Create(request.UserId, request.RoleId, request.ExpiresAt);
            await _userRoleRepository.CreateAsync(userRole, ct);

            return Result.Ok();
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("用户ID不能为空");

            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("角色ID不能为空");
        }
    }
}
