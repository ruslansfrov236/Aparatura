using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateFeatureValidator : AbstractValidator<CreateFeatureDto>
    {
        public CreateFeatureValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a => a.title)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I150Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size))
                .Must( (title) => ! unitOfWork.GetReadRepository<Feature>().Any(a => a.Title == title));
            RuleFor(a => a.iconUrl)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I150Size));
                
            RuleFor(a=>a.HeaderId)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required($"{EntityName.Header} id "))
                     .Must( (headerId) =>!unitOfWork.GetReadRepository<Feature>()
                     .Any(a => a.HeaderId != headerId))
                        .WithMessage(ErrorMessages.NotFound(EntityName.Header));
           
                

        }
    }
}
