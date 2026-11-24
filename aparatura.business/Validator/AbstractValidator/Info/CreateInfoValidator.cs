using aparatura.entity.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateInfoValidator : AbstractValidator<CreateInfoDto>
    {
        public CreateInfoValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a=>a.title).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.I150Size)
                .WithMessage(ErrorMessages.MaxLength( EntityName.Title, ErrorMessages.I150Size))
                .Must(title=> !unitOfWork.GetReadRepository<Info>().Any(a=>a.Title==title))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
            RuleFor(a => a.content)
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I200Size))
                .Must(content =>
                    string.IsNullOrWhiteSpace(content) ||
                    !unitOfWork.GetReadRepository<Info>()
                        .Any(a => a.Content == content))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));
            RuleFor(a => a.desc).NotEmpty()
               .WithMessage(ErrorMessages.Required(EntityName.Desc))
               .MaximumLength(ErrorMessages.descSize)
               .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.descSize))
               .Must(content=>  !unitOfWork.GetReadRepository<Info>().Any(a => a.Description == content))
               .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));
            RuleFor(x => x.InfoType)
       .Must(value => Enum.IsDefined(typeof(InfoType), value))
       .WithMessage(ErrorMessages.InvalidEnumValue(EntityName.InfoType))
       .Must(infoType  =>
           !unitOfWork
               .GetReadRepository<Info>()
               .Any(x => x.InfoType == infoType))
       .WithMessage(ErrorMessages.AlreadyExists(EntityName.InfoType));
        }
    }
}
