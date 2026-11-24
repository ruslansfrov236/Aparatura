using aparatura.data.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateLegalDocumentValidator : AbstractValidator<CreateLegalDocumentDto>
    {
        public CreateLegalDocumentValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(a => a.title).NotEmpty()
               .WithMessage(ErrorMessages.Required(EntityName.Title))
               .MaximumLength(ErrorMessages.I150Size)
               .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size))
               .Must( (title) => ! unitOfWork.GetReadRepository<LegalDocument>().Any(a => a.Title == title))
               .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
            RuleFor(a => a.content).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Content))
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I200Size))
                .Must( (content) =>  !unitOfWork.GetReadRepository<LegalDocument>().Any(a => a.Content == content))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));
            RuleFor(x => x.LegalDocumentType)
                .Must(value => Enum.IsDefined(typeof(LegalDocumentType), value))
                .WithMessage(ErrorMessages.InvalidEnumValue(EntityName.LegalDocumentType))
                .Must( (infoType) =>
                     !unitOfWork.GetReadRepository<LegalDocument>()
                .Any(x => x.LegalDocumentType == infoType))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.LegalDocumentType));
        }
    }
}
