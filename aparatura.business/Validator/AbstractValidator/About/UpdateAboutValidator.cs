using aparatura.entity.Dto.Generic;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
    {
      
        public UpdateAboutValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
           
            RuleFor(a => a.Title)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize));
                             

            RuleFor(a => a.Description)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Desc))
                .MaximumLength(ErrorMessages.I1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.I1000));
                    

            string[] imageTypes = { ".png", ".jpg", ".jpeg" };

            RuleFor(a => a.UploadFile)
                .NotNull()
                .WithMessage(ErrorMessages.FileRequired)
                .Must(file => file.Length > 0)
                .WithMessage(ErrorMessages.Required(EntityName.Photo))
                .Must(file => file.Length <= 5 * 1024 * 1024)
                .WithMessage(ErrorMessages.MaxFileSize(5))
                .Must(file =>
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    return imageTypes.Contains(extension);
                })
                .WithMessage(ErrorMessages.InvalidFileType(imageTypes));
        }
    }
}

