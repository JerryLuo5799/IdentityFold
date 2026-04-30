using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Auth;

public static class Login
{
    public record Command(
        string Email,
        string Password
    ) : IRequest<Result<LoginResult>>;

    public record LoginResult(
        Guid UserId,
        string Username,
        string Email,
        string Token,
        DateTime ExpiresAt
    );

    public class Handler : IRequestHandler<Command, Result<LoginResult>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;

        public Handler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Result<LoginResult>> Handle(Command request, CancellationToken ct)
        {
            // Find user by email
            var users = await _userRepository.GetPagedAsync(1, 1, request.Email, ct);
            var user = users.Users.FirstOrDefault();

            if (user == null)
                return Result<LoginResult>.Fail("邮箱或密码错误");

            // Check if user is active
            if (user.Status != Domain.Enums.UserStatus.Active)
                return Result<LoginResult>.Fail("账户已被禁用");

            // Verify password
            if (string.IsNullOrEmpty(user.PasswordHash) || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                return Result<LoginResult>.Fail("邮箱或密码错误");

            // Generate JWT token
            var roles = new List<string>(); // TODO: Get user roles from repository
            var token = _jwtTokenService.GenerateToken(user.Id, user.Username, user.Email, roles);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            return Result<LoginResult>.Ok(new LoginResult(
                user.Id,
                user.Username,
                user.Email,
                token,
                expiresAt
            ));
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱不能为空")
                .EmailAddress().WithMessage("邮箱格式不正确");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("密码不能为空");
        }
    }
}
