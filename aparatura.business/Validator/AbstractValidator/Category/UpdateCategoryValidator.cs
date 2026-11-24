namespace aparatura.business.Validator.AbstractValidator;

public sealed class UpdateCategoryValidator:AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryValidator(IUnitOfWork unitOfWork)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        
        RuleFor(x => x.name)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Name))
            .MaximumLength(ErrorMessages.titleSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Name, ErrorMessages.titleSize));
            
        RuleFor(x => x.iconUrl)
            .MaximumLength(ErrorMessages.I1000)
            .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000));

        RuleFor(c => c.description)
            .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Desc))
            .MaximumLength(ErrorMessages.descSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize));





    }
}
