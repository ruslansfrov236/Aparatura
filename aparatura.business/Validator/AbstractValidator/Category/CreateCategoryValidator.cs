namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateCategoryValidator:AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator(IUnitOfWork unitOfWork)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x.name)
                .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Category))
                .MaximumLength(ErrorMessages.titleSize).WithMessage(ErrorMessages.MaxLength(EntityName.Name , ErrorMessages.titleSize))
                .Must( (name) =>! unitOfWork.GetReadRepository<Category>().Any(c => c.Name == name))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Name));
             RuleFor(x => x.iconUrl)
                .MaximumLength(ErrorMessages.I1000).WithMessage(ErrorMessages.MaxLength(EntityName.IconUrl, ErrorMessages.I1000))
                .Must( (iconUrl) => !  unitOfWork.GetReadRepository<Category>().Any(c => c.İconUrl == iconUrl))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.Name))

                .Must(desc=> !unitOfWork.GetReadRepository<Category>().Any(a=>a.Description==desc))
                 .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));;

        }
    }
}
