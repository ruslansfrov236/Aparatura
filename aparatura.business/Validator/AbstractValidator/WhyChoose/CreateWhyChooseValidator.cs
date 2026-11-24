namespace aparatura.business.Validator.AbstractValidator;

public sealed class CreateWhyChooseValidator:AbstractValidator<CreateWhyChooseDto>
{
 public CreateWhyChooseValidator(IUnitOfWork unitOfWork)
 {
  RuleLevelCascadeMode = CascadeMode.Stop;
  RuleFor(a => a.title)
   .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Title))
   .MaximumLength(ErrorMessages.I200Size)
   .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I200Size))
   .Must(title => !unitOfWork.GetReadRepository<WhyChoose>().Any(a => a.Title == title))
   .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title));
  RuleFor(a => a.desc)
   .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
   .MaximumLength(ErrorMessages.descSize)
   .WithMessage(ErrorMessages.MaxLength(EntityName.Desc, ErrorMessages.descSize))
   .Must(title => !unitOfWork.GetReadRepository<WhyChoose>().Any(a => a.Description == title))
   .WithMessage(ErrorMessages.AlreadyExists(EntityName.Desc));
  RuleFor(a => a.content)
   .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Content))
   .MaximumLength(ErrorMessages.I1000)
   .WithMessage(ErrorMessages.MaxLength(EntityName.Content, ErrorMessages.I1000))
   .Must(title => !unitOfWork.GetReadRepository<WhyChoose>().Any(a => a.Content == title))
   .WithMessage(ErrorMessages.AlreadyExists(EntityName.Content));;

  RuleFor(a => a.voice)
   .NotEmpty().WithMessage(ErrorMessages.Required(EntityName.Voice))
   .InclusiveBetween(0, ErrorMessages.titleSize)
   .WithMessage(ErrorMessages.MaxLength(EntityName.Voice, ErrorMessages.titleSize))
   .GreaterThan(0)
   .WithMessage(ErrorMessages.NonNegative(EntityName.Voice));


 }   
}