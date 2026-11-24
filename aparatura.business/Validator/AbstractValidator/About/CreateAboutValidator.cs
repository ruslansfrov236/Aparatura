namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateAboutValidator : AbstractValidator<CreateAboutDto>
    {


        public CreateAboutValidator(IUnitOfWork unitOfWork)
        {

            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a => a.Title)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize))
                .Must( (title) =>
                     !unitOfWork.GetReadRepository<About>()
                        .Any(a => a.Title == title))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
            RuleFor(a => a.Content)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Content))
                .MaximumLength(ErrorMessages.I1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I1000))
                .Must( (content) =>
                   !  unitOfWork.GetReadRepository<About>()
                        .Any(a => a.Content == content))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));
            RuleFor(a => a.Description)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Desc))
                .MaximumLength(ErrorMessages.I1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.I1000))
                .Must( (description) =>
                    ! unitOfWork.GetReadRepository<About>()
                        .Any(a => a.Description == description))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));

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

