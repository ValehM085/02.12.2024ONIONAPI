using FluentValidation;
using Service.Helpers.DTOs.Region;

namespace Onion_Api.Helpers.Validators
{
    public class RegionCreateDtoValidator : AbstractValidator<RegionCreateDto>
    {
        public RegionCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Name).NotNull().WithMessage("Name is required");
        }
    }
}
