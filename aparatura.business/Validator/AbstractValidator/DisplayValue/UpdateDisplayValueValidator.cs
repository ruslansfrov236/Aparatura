namespace aparatura.business.Validator.AbstractValidator;

public class UpdateDisplayValueValidator:AbstractValidator<UpdateDisplayValueDto>
{

    public UpdateDisplayValueValidator(IUnitOfWork unitOfWork)
    {
       
        RuleFor(a => a.title).NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size));


        RuleFor(a => a.value).NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Value))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Value, ErrorMessages.I200Size));

    }
}