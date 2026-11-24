namespace aparatura.business.Validator.AbstractValidator;

public sealed class LoginValidator:AbstractValidator<LoginDto>
{
   
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Email))
                .EmailAddress()
                .WithMessage(ErrorMessages.InvalidEmail)
                .MaximumLength(255)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Email, 255));

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Password))
                .MinimumLength(8)
                .WithMessage(ErrorMessages.MinLength(EntityName.Password, 8))
                .MaximumLength(ErrorMessages.titleSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Password, ErrorMessages.titleSize));
        }
    }
