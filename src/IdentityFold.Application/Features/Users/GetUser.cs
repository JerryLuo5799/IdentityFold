using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class GetUser
{
    public record Query(Guid Id) : IRequest<Result<UserDto>>;

    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string? Phone,
        string Status,
        DateTime CreatedAt
    );

    public class Handler : IRequestHandler<Query, Result<UserDto>>
    {
        private readonly IUserRepository _userRepository;

        public Handler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<UserDto>> Handle(Query request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(request.Id, ct);

            if (user == null)
                return Result<UserDto>.Fail("用户不存在");

            var dto = new UserDto(
                user.Id,
                user.Username,
                user.Email,
                user.Phone,
                user.Status.ToString(),
                user.CreatedAt
            );

            return Result<UserDto>.Ok(dto);
        }
    }
}
