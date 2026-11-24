namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class UpdateHeaderValidator : AbstractValidator<UpdateHeaderDto>
    {
        public UpdateHeaderValidator(IUnitOfWork unitOfWork)
        {
         
           
           
            RuleFor(a => a.Title).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Title))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize));

            RuleFor(a => a.Content).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Content))
                .MaximumLength(ErrorMessages.I200Size)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I200Size));
                
            
            RuleFor(a => a.Description).NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Desc))
                .MaximumLength(ErrorMessages.descSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize));

            string[] imageTypes = { ".png", ".jpg", ".jpeg" };

            RuleFor(x => x.UploadFile)
                .Must(file => file == null || file.Length <= 5 * 1024 * 1024)
                .WithMessage(ErrorMessages.MaxFileSize(5))
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    return imageTypes.Contains(extension);
                })
                .WithMessage(ErrorMessages.InvalidFileType(imageTypes));

            RuleFor(x => x.UploadBackgroundImage)
                .Must(file => file == null || file.Length <= 5 * 1024 * 1024)
                .WithMessage(ErrorMessages.MaxFileSize(5))
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    return imageTypes.Contains(extension);
                })
                .WithMessage(ErrorMessages.InvalidFileType(imageTypes));
        }
    }
}
