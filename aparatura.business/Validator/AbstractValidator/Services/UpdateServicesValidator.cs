namespace aparatura.business.Validator.AbstractValidator;

public sealed class UpdateServicesValidator:AbstractValidator<UpdateServicesDto>
{
    public UpdateServicesValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(a => a.title)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size));

        RuleFor(a => a.description)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Desc))
            .MaximumLength(ErrorMessages.descSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize));
        RuleFor(a => a.iconUrl)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.IconUrl))
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000));
    }
}