using FluentValidation;
using NetShop.Core.Abstractions.Localization;

namespace NetShop.Application.Features.Products.Commands.CreateProduct
{
	public class CreateProductValidator : AbstractValidator<CreateProductCommand>
	{
		public CreateProductValidator(ILocalizer localizer)
		{
			RuleFor(x => x.Name).NotEmpty().WithMessage(localizer["Product:NameIsRequired"]);
			RuleFor(x => x.Price).GreaterThan(0).WithMessage(localizer["Product:PriceGreaterThanZero"]);
			RuleFor(x => x.Stock).GreaterThan(0).WithMessage(localizer["Product:StockGreaterThanZero"]);
		}
	}
}
