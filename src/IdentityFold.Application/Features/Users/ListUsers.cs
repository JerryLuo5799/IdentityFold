using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class ListUsers
{
    public record Query(
        int Page = 1,
        int PageSize = 10,
        string? Keyword = null
    ) : IRequest<Result<PagedResult<UserDto>>>;

    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        string? Phone,
        string Status,
        DateTime CreatedAt
    );

    public record PagedResult<T>(
        List<T> Items,
        int Total,
        int Page,
        int PageSize
    );

    public class Handler : IRequestHandler<Query, Result<PagedResult<UserDto>>>
    {
        private readonly IUserRepository _userRepository;

        public Handler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<PagedResult<UserDto>>> Handle(Query request, CancellationToken ct)
        {
            var (users, total) = await _userRepository.GetPagedAsync(
                request.Page,
                request.PageSize,
                request.Keyword,
                ct);

            var dtos = users.Select(u => new UserDto(
                u.Id,
                u.Username,
                u.Email,
                u.Phone,
                u.Status.ToString(),
                u.CreatedAt
            )).ToList();

            var result = new PagedResult<UserDto>(
                dtos,
                total,
                request.Page,
                request.PageSize
            );

            return Result<PagedResult<UserDto>>.Ok(result);
        }
    }
}
