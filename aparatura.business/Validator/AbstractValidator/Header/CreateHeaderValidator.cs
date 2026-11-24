using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public class CreateHeaderValidator : AbstractValidator<CreateHeaderDto>
    {

        public CreateHeaderValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a=>a.Title).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize))
                 .Must( (title) =>
                         !unitOfWork.GetReadRepository<Header>()
                            .Any(a => a.Title == title))
                    .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title)); 
            RuleFor(a=>a.Content).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Content))
                .MaximumLength(1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, 1000))
                .Must( (title) =>
                     !unitOfWork.GetReadRepository<Header>()
                        .Any(a => a.Content == title))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content)); 
            RuleFor(a => a.Description).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Desc))
                .MaximumLength(ErrorMessages.descSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize))
                 .Must( (desc) =>
                         !unitOfWork.GetReadRepository<Header>()
                            .Any(a => a.Description == desc))
                    .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));

            string[] imageTypes = { ".png", ".jpg", ".jpeg" ,".avif"};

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
           
            RuleFor(a => a.UploadBackgroundImage)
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
