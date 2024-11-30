using FluentValidation;
using Service.Helpers.DTOs.Region;

namespace Onion_Api.Helpers.Validators.Region
{
    public class RegionEditDtoValidator : AbstractValidator<RegionEditDto>
    {
        public RegionEditDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Name).NotNull().WithMessage("Name is required");
        }
    }
}
