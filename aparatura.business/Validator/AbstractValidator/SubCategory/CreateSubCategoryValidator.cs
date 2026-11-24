

using aparatura.entity.Dto.Generic;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class CreateSubCategoryValidator : AbstractValidator<CreateSubCategoryDto>
    {
        public CreateSubCategoryValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(a=>a.name)
                .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Name))
                .MaximumLength(ErrorMessages.titleSize).WithMessage(ErrorMessages.MaxLength(EntityName.SubCategory, ErrorMessages.titleSize))
                .MustAsync(async (name, cancellation) => await unitOfWork.GetReadRepository<SubCategory>().AnyAsync(c => c.Name == name))
                .WithMessage(ErrorMessages.AlreadyExists(EntityName.SubCategory));
            RuleFor(a => a.categoryId)
               .NotEmpty().WithMessage(ErrorMessages.Required($"{EntityName.Category} Id"))
               .MustAsync(async (categoryId, cancellation) => await unitOfWork.GetReadRepository<Category>().AnyAsync(c => c.Id == categoryId))
               .WithMessage(ErrorMessages.NotFound(EntityName.Category));
        }
    }
}
