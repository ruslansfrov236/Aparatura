namespace aparatura.business.Validator.AbstractValidator;

public abstract  class CreateStatisticaValidator:AbstractValidator<CreateStatisticDto>
{
    public CreateStatisticaValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(a => a.title).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize))
            .Must(title => !unitOfWork.GetReadRepository<Statistic>().Any(a => a.Title == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
        
        RuleFor(a => a.value).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Value, ErrorMessages.titleSize))
            .Must(title => !unitOfWork.GetReadRepository<Statistic>().Any(a => a.Value == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Value));
        
        RuleFor(a => a.AboutId).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.About))
            .Must(AboutId => !unitOfWork.GetReadRepository<About>().Any(a => a.Id == AboutId))
            .WithMessage(ErrorMessages.NotFound(EntityName.About));
        
    }
    
}