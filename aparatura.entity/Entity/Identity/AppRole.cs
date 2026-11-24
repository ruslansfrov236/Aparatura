namespace aparatura.entity.Entity.Identity;

public class AppRole:IdentityRole<string>
{
    public RoleModel RoleModel { get; set; }
}