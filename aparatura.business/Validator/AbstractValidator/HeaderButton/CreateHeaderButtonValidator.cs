using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateHeaderButtonValidator : AbstractValidator<CreateHeaderButtonDto>
    {
        public CreateHeaderButtonValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(a => a.title).NotEmpty()
           .WithMessage(ErrorMessages.Required(EntityName.Title))
           .MaximumLength(ErrorMessages.titleSize)
           .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.titleSize))
            .Must((title) =>
                    ! unitOfWork.GetReadRepository<About>()
                       .Any(a => a.Title == title))
               .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
            RuleFor(x => x.url)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required(EntityName.Url))
                .MaximumLength(ErrorMessages.descSize)
                .WithMessage(ErrorMessages.MaxLength(EntityName.Url, ErrorMessages.descSize))
                .Must(BeValidUrlOrIcon)
                .WithMessage(ErrorMessages.UrlFormat)
                .Must( (url) =>
                    ! unitOfWork.GetReadRepository<HeaderButton>()
                        .Any(x => x.Url == url))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Url));


            RuleFor(x => x.HeaderId)
               .NotEmpty()
               .WithMessage(ErrorMessages.Required($"{EntityName.Header} Id"))
               .Must( (headerId ) =>
                   ! unitOfWork
                       .GetReadRepository<Header>()
                       .Any(x => x.Id != headerId))
               .WithMessage(ErrorMessages.NotFound(EntityName.Header));

            RuleFor(x => x.iconUrl)
                .MaximumLength(ErrorMessages.I1000)
                .WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000))
                .Must((iconUrl) => !unitOfWork.GetReadRepository<HeaderButton>().Any(c => c.IconUrl == iconUrl))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.IconUrl));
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
