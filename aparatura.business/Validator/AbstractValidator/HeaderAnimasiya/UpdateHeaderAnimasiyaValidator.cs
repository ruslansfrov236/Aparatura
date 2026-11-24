namespace aparatura.business.Validator.AbstractValidator;

public sealed class UpdateHeaderAnimasiyaValidator:AbstractValidator<UpdateHeaderAnimasiyaDto>
{
    public UpdateHeaderAnimasiyaValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
       
        RuleFor(a => a.title)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size));
        RuleFor(a => a.content)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I1000));

    }
}