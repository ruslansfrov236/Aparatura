public sealed class CreateRoleValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleValidator(RoleManager<AppRole> roleManager)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ErrorMessages.Required(EntityName.Title))
            .MaximumLength(ErrorMessages.I150Size)
            .WithMessage(ErrorMessages.MaxLength(EntityName.Title, ErrorMessages.I150Size))
            .Must(name => !roleManager.Roles.Any(x => x.Name == name))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.Title))
            .Must(name => Enum.GetNames<RoleModel>()
                .Any(x => !x.Equals(name, StringComparison.OrdinalIgnoreCase)))
            .WithMessage(ErrorMessages.InvalidValue(EntityName.Name));
        RuleFor(x => x.Role)
            .Must(value => Enum.IsDefined(typeof(RoleModel), value))
            .WithMessage(ErrorMessages.InvalidEnumValue(EntityName.InfoType))
            .Must(value => !roleManager.Roles.Any(x => x.RoleModel == value))
            .WithMessage(ErrorMessages.AlreadyExists(EntityName.InfoType));
    }
}