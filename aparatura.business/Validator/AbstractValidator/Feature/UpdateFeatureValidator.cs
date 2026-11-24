using aparatura.data.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class UpdateFeatureValidator : AbstractValidator<UpdateFeatureDto>
    {
        public UpdateFeatureValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
           
            RuleFor(a => a.title)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I150Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size));
                
            RuleFor(a => a.iconUrl)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I150Size))
                .Matches(@"^<i\s+class=""[^""]+""></i>$")
                .WithMessage(ErrorMessages.InvalidFormat(EntityName.IconUrl));

            RuleFor(a => a.HeaderId)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required($"{EntityName.Header} id "));

        }
    }
}
