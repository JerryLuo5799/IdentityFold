using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Auth;

public static class ResetPassword
{
    public record Command(
        string Token,
        string NewPassword
    ) : IRequest<Result>;

    public class Handler : IRequestHandler<Command, Result>
    {
        private readonly IPasswordResetTokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public Handler(
            IPasswordResetTokenRepository tokenRepository,
            IUserRepository userRepository,
            IPasswordHasher passwordHasher)
        {
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result> Handle(Command request, CancellationToken ct)
        {
            var resetToken = await _tokenRepository.GetByTokenAsync(request.Token, ct);

            if (resetToken == null)
                return Result.Fail("无效的重置令牌");

            if (resetToken.IsUsed)
                return Result.Fail("重置令牌已使用");

            if (resetToken.IsExpired)
                return Result.Fail("重置令牌已过期");

            var user = await _userRepository.GetByIdAsync(resetToken.UserId, ct);
            if (user == null)
                return Result.Fail("用户不存在");

            // Update password
            var hashedPassword = _passwordHasher.HashPassword(request.NewPassword);
            user.SetPassword(hashedPassword);
            await _userRepository.UpdateAsync(user, ct);

            // Mark token as used
            resetToken.MarkAsUsed();
            await _tokenRepository.UpdateAsync(resetToken, ct);

            return Result.Ok();
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("重置令牌不能为空");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("新密码不能为空")
                .MinimumLength(6).WithMessage("密码长度不能少于6个字符");
        }
    }
}
