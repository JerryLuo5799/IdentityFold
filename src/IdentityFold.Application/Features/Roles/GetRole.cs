using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Roles;

public static class GetRole
{
    public record Query(Guid Id) : IRequest<Result<RoleDto>>;

    public record RoleDto(
        Guid Id,
        string Name,
        string Code,
        string? Description,
        bool IsGlobal,
        Guid? ApplicationId,
        DateTime CreatedAt
    );

    public class Handler : IRequestHandler<Query, Result<RoleDto>>
    {
        private readonly IRoleRepository _roleRepository;

        public Handler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<RoleDto>> Handle(Query request, CancellationToken ct)
        {
            var role = await _roleRepository.GetByIdAsync(request.Id, ct);

            if (role == null)
                return Result<RoleDto>.Fail("角色不存在");

            var dto = new RoleDto(
                role.Id,
                role.Name,
                role.Code,
                role.Description,
                role.IsGlobal,
                role.ApplicationId,
                role.CreatedAt
            );

            return Result<RoleDto>.Ok(dto);
        }
    }
}
