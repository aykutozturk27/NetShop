using FluentValidation;
using NetShop.Core.Abstractions.Localization;

namespace NetShop.Application.Features.Auth.Commands.Register
{
	public class RegisterValidator : AbstractValidator<RegisterCommand>
	{
		public RegisterValidator(ILocalizer localizer)
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage(localizer["User:EmailIsRequired"])
				.EmailAddress().WithMessage(localizer["User:InvalidEmailAddress"]);

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage(localizer["User:PasswordIsRequired"]);

			RuleFor(x => x.Role)
				.NotEmpty().WithMessage(localizer["User:RoleIsRequired"]);
		}
	}
}
