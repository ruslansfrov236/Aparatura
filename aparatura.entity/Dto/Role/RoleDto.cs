namespace aparatura.entity.Dto;

public sealed record CreateRoleDto(string Name , RoleModel Role);
public sealed record UpdateRoleDto(string id,string name , RoleModel Role);
