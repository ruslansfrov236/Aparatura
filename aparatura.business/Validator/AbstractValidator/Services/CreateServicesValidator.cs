namespace aparatura.business.Validator.AbstractValidator;

public sealed class CreateServicesValidator:AbstractValidator<CreateServicesDto>
{
    public CreateServicesValidator(IUnitOfWork unitOfWork)
    {
        
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(a => a.title)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size))
            .Must(title => !unitOfWork.GetReadRepository<Services>().Any(a => a.Title == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
        RuleFor(a => a.description)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Desc))
            .MaximumLength(ErrorMessages.descSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize))
            .Must(title => !unitOfWork.GetReadRepository<Services>().Any(a => a.Description == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));
        RuleFor(a => a.iconUrl)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.IconUrl))
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000))
            .Must(title => !unitOfWork.GetReadRepository<Services>().Any(a => a.IconUrl == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));;
    }
}