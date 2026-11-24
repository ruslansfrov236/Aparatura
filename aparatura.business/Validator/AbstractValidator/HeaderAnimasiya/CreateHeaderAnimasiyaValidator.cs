namespace aparatura.business.Validator.AbstractValidator;

public sealed class CreateHeaderAnimasiyaValidator:AbstractValidator<CreateHeaderAnimasiyaDto>
{
    public CreateHeaderAnimasiyaValidator(IUnitOfWork unitOfWork)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(a => a.title)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size))
            .Must(title => !unitOfWork.GetReadRepository<HeaderAnimasiya>().Any(a => a.Title == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
        RuleFor(a => a.content)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I1000))
            .Must(title => !unitOfWork.GetReadRepository<HeaderAnimasiya>().Any(a => a.Content == title))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));;

    }
}