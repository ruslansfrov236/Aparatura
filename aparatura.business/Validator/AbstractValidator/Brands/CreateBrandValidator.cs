using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateBrandValidator : AbstractValidator<CreateBrandDto>
    {
        public CreateBrandValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a=>a.Name)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Name))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Name, ErrorMessages.titleSize))
                .MustAsync(async (name , CancellationToken)=> await unitOfWork.GetReadRepository<Brands>().AnyAsync(a=>a.Name == name))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Name));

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
