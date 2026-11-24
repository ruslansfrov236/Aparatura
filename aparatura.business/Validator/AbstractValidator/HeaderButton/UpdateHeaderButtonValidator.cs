using aparatura.data.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class UpdateHeaderButtonValidator : AbstractValidator<UpdateHeaderButtonDto>
    {
        public UpdateHeaderButtonValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
          
            RuleFor(a => a.title).NotEmpty()
          .WithMessage(ErrorMessages.Required(EntityName.Title))
          .MaximumLength(ErrorMessages.titleSize)
          .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize));


            RuleFor(x => x.url)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Url))
                .MaximumLength(ErrorMessages.descSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Url, ErrorMessages.descSize))
                .Must(BeValidUrlOrIcon)
                .WithMessage(ErrorMessages.UrlFormat);



            RuleFor(x => x.HeaderId)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required($"{EntityName.Header} Id"));

            RuleFor(x => x.iconUrl)
                .MaximumLength(ErrorMessages.I1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000));

        }
        private static bool BeValidUrlOrIcon(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;


            if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return true;
            }

            
            if (value.StartsWith("#", StringComparison.OrdinalIgnoreCase))
            {
                var icon = value[2..].Trim();
                return !string.IsNullOrWhiteSpace(icon);
            }
            if (value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
            {
                var icon = value[2..].Trim();
                return !string.IsNullOrWhiteSpace(icon);
            }
            return false;
        }
    }
}
