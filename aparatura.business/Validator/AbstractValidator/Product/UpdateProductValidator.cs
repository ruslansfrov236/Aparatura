using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Validator.AbstractValidator
{
    public sealed class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator(IUnitOfWork unitOfWork)
        {

            string[] imageTypes = { ".png", ".jpg", ".jpeg" };
            string[] contentTypes = { "image/png", "image/jpeg" };

            RuleFor(a => a.Id)
                .NotEmpty()
                .WithMessage(ErrorMessages.Required("Id"))
                .Must(id => !Guid.TryParse(id, out _))
                .WithMessage(ErrorMessages.InvalidIdFormat);
             RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Name))
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage(ErrorMessages.Required(EntityName.Name))
            .MaximumLength(ErrorMessages.I150Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Name, ErrorMessages.I150Size))
            .Must( (name) =>
                !unitOfWork.GetReadRepository<Product>()
                    .Any(x => !x.IsDeleted && x.Name == name.Trim()))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Name));

        RuleFor(x => x.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Desc))
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage(ErrorMessages.Required(EntityName.Desc))
            .MaximumLength(ErrorMessages.descSize)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize))
            .Must( (desc) =>
                !unitOfWork.GetReadRepository<Product>()
                    .Any(x => !x.IsDeleted && x.Description == desc.Trim()))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage(ErrorMessages.NonNegative(EntityName.Price));

        RuleFor(x => x.Ceo)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Ceo))
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage(ErrorMessages.Required(EntityName.Ceo))
            .MaximumLength(ErrorMessages.I200Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Ceo, ErrorMessages.I200Size));

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Category))
            .Must( (id) =>
                !unitOfWork.GetReadRepository<Category>()
                    .Any(x => !x.IsDeleted && x.Id == id))
            .WithMessage(ErrorMessages.NotFound(EntityName.Category));

        RuleFor(x => x.SubCategoryId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.SubCategory))
            .Must(x => x.Distinct().Count() == x.Count)
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.SubCategory))
            .Must( (ids) =>
            {
                var count =  unitOfWork.GetReadRepository<SubCategory>()
                    .GetWhere(x => !x.IsDeleted && ids.Contains(x.Id))
                    .Count();

                return count == ids.Count;
            })
            .WithMessage(ErrorMessages.NotFound(EntityName.SubCategory));

        RuleFor(x => x.UploadFile)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage(ErrorMessages.FileRequired)
            .Must(file => file.Length > 0)
            .WithMessage(ErrorMessages.Required(EntityName.Photo))
            .Must(file => file.Length <= 5 * 1024 * 1024)
            .WithMessage(ErrorMessages.MaxFileSize(5))
            .Must(file =>
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                return imageTypes.Contains(extension);
            })
            .WithMessage(ErrorMessages.InvalidFileType(imageTypes))
            .Must(file => contentTypes.Contains(file.ContentType.ToLower()))
            .WithMessage(ErrorMessages.InvalidFileType(imageTypes));
        }
    }
}
