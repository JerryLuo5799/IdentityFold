using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Auth;

public static class ForgotPassword
{
    public record Command(
        string Email
    ) : IRequest<Result>;

    public class Handler : IRequestHandler<Command, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordResetTokenRepository _tokenRepository;

        public Handler(
            IUserRepository userRepository,
            IPasswordResetTokenRepository tokenRepository)
        {
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
        }

        public async Task<Result> Handle(Command request, CancellationToken ct)
        {
            var users = await _userRepository.GetPagedAsync(1, 1, request.Email, ct);
            var user = users.Users.FirstOrDefault();

            if (user == null)
            {
                // Don't reveal if user exists or not for security
                return Result.Ok();
            }

            // Create password reset token
            var token = PasswordResetToken.Create(user.Id, TimeSpan.FromHours(24));
            await _tokenRepository.CreateAsync(token, ct);

            // TODO: Send email with reset link
            // For now, just return success
            // In production, send email with link: https://your-domain.com/reset-password?token={token.Token}

            return Result.Ok();
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱不能为空")
                .EmailAddress().WithMessage("邮箱格式不正确");
        }
    }
}
