namespace aparatura.business.Validator.AbstractValidator;

public class UpdateStatisticaValidator : AbstractValidator<UpdateStatisticDto>
{
    public UpdateStatisticaValidator(IUnitOfWork unitOfWork)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
      
        RuleFor(a => a.title).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize));

        RuleFor(a => a.value).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Value, ErrorMessages.titleSize));

        RuleFor(a => a.AboutId).NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.About))
            .Must(AboutId => !unitOfWork.GetReadRepository<About>().Any(a => a.Id == AboutId))
            .WithMessage(ErrorMessages.NotFound(EntityName.About));
    }
}