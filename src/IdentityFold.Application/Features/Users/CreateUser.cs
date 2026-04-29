using FluentValidation;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class CreateUser
{
    public record Command(
        string Username,
        string Email,
        string? Phone
    ) : IRequest<Result<Guid>>;

    public class Handler : IRequestHandler<Command, Result<Guid>>
    {
        private readonly IUserRepository _userRepository;

        public Handler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<Guid>> Handle(Command request, CancellationToken ct)
        {
            var exists = await _userRepository.ExistsByEmailAsync(request.Email, ct);

            if (exists)
                return Result<Guid>.Fail("邮箱已存在");

            var user = User.Create(request.Username, request.Email, request.Phone);

            var userId = await _userRepository.InsertAsync(user, ct);

            return Result<Guid>.Ok(userId);
        }
    }

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("用户名不能为空")
                .MaximumLength(50).WithMessage("用户名不能超过50个字符");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱不能为空")
                .EmailAddress().WithMessage("邮箱格式不正确");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("手机号不能超过20个字符");
        }
    }
}
