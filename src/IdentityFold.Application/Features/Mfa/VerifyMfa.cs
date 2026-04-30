using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.Mfa;

public static class VerifyMfa
{
    public record Command(
        Guid UserId,
        string Code
    ) : IRequest<Result<bool>>;

    public class Handler : IRequestHandler<Command, Result<bool>>
    {
        private readonly IUserMfaRepository _mfaRepository;
        private readonly ITotpService _totpService;

        public Handler(IUserMfaRepository mfaRepository, ITotpService totpService)
        {
            _mfaRepository = mfaRepository;
            _totpService = totpService;
        }

        public async Task<Result<bool>> Handle(Command request, CancellationToken ct)
        {
            var userMfa = await _mfaRepository.GetByUserIdAsync(request.UserId, ct);
            if (userMfa == null)
                return Result<bool>.Fail("MFA 未配置");

            if (!userMfa.IsEnabled)
                return Result<bool>.Fail("MFA 未启用");

            var isValid = _totpService.VerifyCode(userMfa.Secret, request.Code);
            if (!isValid)
                return Result<bool>.Fail("验证码无效");

            return Result<bool>.Ok(true);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("用户ID不能为空");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("验证码不能为空")
                .Length(6).WithMessage("验证码必须是6位数字");
        }
    }
}
