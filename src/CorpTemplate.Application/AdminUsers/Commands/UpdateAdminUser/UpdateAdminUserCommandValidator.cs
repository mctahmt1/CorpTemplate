using FluentValidation;

namespace CorpTemplate.Application.AdminUsers.Commands.UpdateAdminUser;

public sealed class UpdateAdminUserCommandValidator : AbstractValidator<UpdateAdminUserCommand>
{
    public UpdateAdminUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Role)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Role));
        RuleFor(x => x.Password)
            .MaximumLength(128)
            .When(x => !string.IsNullOrWhiteSpace(x.Password));
        RuleFor(x => x.Password)
            .MinimumLength(8)
            .When(x => !string.IsNullOrWhiteSpace(x.Password));
    }
}
