using FluentValidation;
using NetShop.Core.Abstractions.Localization;

namespace NetShop.Application.Features.Auth.Commands.Login
{
	public class LoginValidator : AbstractValidator<LoginCommand>
	{
		public LoginValidator(ILocalizer localizer)
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage(localizer["User:EmailIsRequired"])
				.EmailAddress().WithMessage(localizer["User:InvalidEmailAddress"]);

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage(localizer["User:PasswordIsRequired"]);
		}
	}
}
