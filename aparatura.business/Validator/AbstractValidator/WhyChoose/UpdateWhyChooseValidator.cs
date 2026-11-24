namespace aparatura.business.Validator.AbstractValidator;

public sealed class UpdateWhyChooseValidator:AbstractValidator<UpdateWhyChooseDto>
{

    public UpdateWhyChooseValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
       
        RuleFor(a => a.title)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size));
            
        RuleFor(a => a.desc)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
            .MaximumLength(ErrorMessages.descSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize));
        RuleFor(a => a.content)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I1000));

        RuleFor(a => a.voice)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Voice))
            .InclusiveBetween(0, ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Voice, ErrorMessages.titleSize))
            .GreaterThan(0)
            .WithMessage(ErrorMessages.NonNegative(EntityName.Voice));
    }
}