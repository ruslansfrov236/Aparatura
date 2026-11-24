namespace aparatura.business.Validator.AbstractValidator;

public sealed class UpdateRoleValidator:AbstractValidator<UpdateRoleDto>
{

    public UpdateRoleValidator(RoleManager<AppRole> roleManager)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
      
        RuleFor(x => x.name)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I150Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size));
          
          
               
        RuleFor(x => x.Role)
            .Must(value => Enum.IsDefined(typeof(RoleModel), value))
            .WithMessage(ErrorMessages.InvalidEnumValue(EntityName.InfoType));

    }
}