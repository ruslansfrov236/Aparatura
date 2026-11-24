using aparatura.entity.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed  class UpdateInfoValidator:AbstractValidator<UpdateInfoDto>
    {
        public UpdateInfoValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
           

            RuleFor(a => a.title).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I150Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size));

            RuleFor(a => a.content)
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I200Size));
            RuleFor(a => a.desc).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Desc))
                .MaximumLength(ErrorMessages.descSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.descSize));
            RuleFor(x => x.InfoType)
                .Must(value => Enum.IsDefined(typeof(InfoType), value))
                .WithMessage(ErrorMessages.InvalidEnumValue(EntityName.InfoType));
               
        }
    }
}
