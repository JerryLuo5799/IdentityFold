using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using MediatR;

namespace IdentityFold.Application.Features.OidcClients;

public static class GetOidcClient
{
    public record Query(Guid Id) : IRequest<Result<OidcClientDto>>;

    public record OidcClientDto(
        Guid Id,
        string Name,
        string ClientId,
        string ClientSecret,
        string? Description,
        string? Icon,
        string Status,
        string[] RedirectUris,
        int AccessTokenLifetime,
        int RefreshTokenLifetime,
        DateTime CreatedAt
    );

    public class Handler : IRequestHandler<Query, Result<OidcClientDto>>
    {
        private readonly IOidcClientRepository _oidcClientRepository;

        public Handler(IOidcClientRepository oidcClientRepository)
        {
            _oidcClientRepository = oidcClientRepository;
        }

        public async Task<Result<OidcClientDto>> Handle(Query request, CancellationToken ct)
        {
            var client = await _oidcClientRepository.GetByIdAsync(request.Id, ct);

            if (client == null)
                return Result<OidcClientDto>.Fail("应用不存在");

            var dto = new OidcClientDto(
                client.Id,
                client.Name,
                client.ClientId,
                client.ClientSecret,
                client.Description,
                client.Icon,
                client.Status.ToString(),
                client.RedirectUris,
                client.AccessTokenLifetime,
                client.RefreshTokenLifetime,
                client.CreatedAt
            );

            return Result<OidcClientDto>.Ok(dto);
        }
    }
}
