using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Auth;

public static class Login
{
    public record Command(
        string Email,
        string Password,
        string IpAddress,
        string? UserAgent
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
        private readonly ILoginLogRepository _loginLogRepository;

        public Handler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
            ILoginLogRepository loginLogRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
            _loginLogRepository = loginLogRepository;
        }

        public async Task<Result<LoginResult>> Handle(Command request, CancellationToken ct)
        {
            // Find user by email
            var users = await _userRepository.GetPagedAsync(1, 1, request.Email, ct);
            var user = users.Users.FirstOrDefault();

            if (user == null)
            {
                await _loginLogRepository.CreateAsync(
                    LoginLog.CreateFailure(request.Email, request.IpAddress, request.UserAgent, "用户不存在"), ct);
                return Result<LoginResult>.Fail("邮箱或密码错误");
            }

            // Check if user is active
            if (user.Status != Domain.Enums.UserStatus.Active)
            {
                await _loginLogRepository.CreateAsync(
                    LoginLog.CreateFailure(request.Email, request.IpAddress, request.UserAgent, "账户已禁用"), ct);
                return Result<LoginResult>.Fail("账户已被禁用");
            }

            // Check for too many failed attempts
            var failedCount = await _loginLogRepository.GetFailedLoginCountAsync(request.Email, TimeSpan.FromMinutes(15), ct);
            if (failedCount >= 5)
            {
                await _loginLogRepository.CreateAsync(
                    LoginLog.CreateFailure(request.Email, request.IpAddress, request.UserAgent, "登录尝试次数过多"), ct);
                return Result<LoginResult>.Fail("登录尝试次数过多，请15分钟后再试");
            }

            // Verify password
            if (string.IsNullOrEmpty(user.PasswordHash) || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                await _loginLogRepository.CreateAsync(
                    LoginLog.CreateFailure(request.Email, request.IpAddress, request.UserAgent, "密码错误"), ct);
                return Result<LoginResult>.Fail("邮箱或密码错误");
            }

            // Record successful login
            await _loginLogRepository.CreateAsync(
                LoginLog.CreateSuccess(user.Id, request.Email, request.IpAddress, request.UserAgent), ct);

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

            RuleFor(x => x.IpAddress)
                .NotEmpty().WithMessage("IP地址不能为空");
        }
    }
}
