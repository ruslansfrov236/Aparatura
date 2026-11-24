namespace aparatura.business.Validator.AbstractValidator;

public sealed class CreateDisplayValueValidator : AbstractValidator<CreateDisplayValueDto>
{
    public CreateDisplayValueValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(a => a.title).NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size).WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size))
            .Must(title => !unitOfWork.GetReadRepository<DisplayValue>().Any(a => a.Title == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
        
        RuleFor(a => a.value).NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Value))
            .MaximumLength(ErrorMessages.I200Size).WithMessage(ErrorMessages.MaxLength(EntityName.Value, ErrorMessages.I200Size))
            .Must(title => !unitOfWork.GetReadRepository<DisplayValue>().Any(a => a.Value == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Value));
    }
    
}