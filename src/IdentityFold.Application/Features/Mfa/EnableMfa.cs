using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Mfa;

public static class EnableMfa
{
    public record Command(Guid UserId) : IRequest<Result<MfaSetupResult>>;

    public record MfaSetupResult(
        string Secret,
        string QrCodeUri
    );

    public class Handler : IRequestHandler<Command, Result<MfaSetupResult>>
    {
        private readonly IUserMfaRepository _mfaRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITotpService _totpService;

        public Handler(
            IUserMfaRepository mfaRepository,
            IUserRepository userRepository,
            ITotpService totpService)
        {
            _mfaRepository = mfaRepository;
            _userRepository = userRepository;
            _totpService = totpService;
        }

        public async Task<Result<MfaSetupResult>> Handle(Command request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<MfaSetupResult>.Fail("用户不存在");

            var existingMfa = await _mfaRepository.GetByUserIdAsync(request.UserId, ct);
            if (existingMfa != null && existingMfa.IsEnabled)
                return Result<MfaSetupResult>.Fail("MFA 已启用");

            var secret = _totpService.GenerateSecret();
            var qrCodeUri = _totpService.GenerateQrCodeUri(secret, user.Email, "IdentityFold");

            if (existingMfa == null)
            {
                var userMfa = UserMfa.Create(request.UserId, secret);
                await _mfaRepository.CreateAsync(userMfa, ct);
            }
            else
            {
                // Update existing MFA with new secret
                await _mfaRepository.UpdateAsync(existingMfa, ct);
            }

            return Result<MfaSetupResult>.Ok(new MfaSetupResult(secret, qrCodeUri));
        }
    }
}
