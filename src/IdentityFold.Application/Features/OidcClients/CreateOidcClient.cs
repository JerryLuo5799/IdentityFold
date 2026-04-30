using FluentValidation;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using IdentityFold.Application.Common.Interfaces;
using MediatR;

namespace IdentityFold.Application.Features.OidcClients;

public static class CreateOidcClient
{
    public record Command(
        string Name,
        string ClientId,
        string? Description
    ) : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly IOidcClientRepository _oidcClientRepository;

        public Handler(IOidcClientRepository oidcClientRepository)
        {
            _oidcClientRepository = oidcClientRepository;
        }

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            var exists = await _oidcClientRepository.ExistsByClientIdAsync(request.ClientId, ct);

            if (exists)
                return Result<Guid>.Fail("客户端ID已存在");

            var client = OidcClient.Create(request.Name, request.ClientId, request.Description);

            var id = await _oidcClientRepository.InsertAsync(client, ct);

            return Result<Guid>.Ok(id);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("应用名称不能为空")
                .MaximumLength(100).WithMessage("应用名称不能超过100个字符");

            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage("客户端ID不能为空")
                .MaximumLength(100).WithMessage("客户端ID不能超过100个字符");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("描述不能超过500个字符");
        }
    }
}
