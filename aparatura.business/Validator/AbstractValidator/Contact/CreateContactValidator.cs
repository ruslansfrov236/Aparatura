namespace aparatura.business.Validator.AbstractValidator;

public sealed class CreateContactValidator:AbstractValidator<CreateContactDto>
{

    public CreateContactValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(a => a.Adress).NotEmpty().WithMessage(ErrorMessages.NotFound(""));
    }
}