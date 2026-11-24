namespace aparatura.business.Concrete.Manager;

public sealed class RoleManager(RoleManager<AppRole> roleManager):IRoleManager
{
    public async Task<PaginationDto<AppRole>> GetAllAsync(Pagination model)
    {
        var items =  roleManager.Roles;
        var count = await items.CountAsync();
        var totalPages = (int)Math.Ceiling((double)count / model.size);
        var roles = await items.Skip((model.page - 1) * model.size)
            .Take(model.size)
            .ToListAsync();

        return new PaginationDto<AppRole>()
        {
            Items = roles,
            CurrentPage = model.page,
            PageSize = model.size,
            TotalCount = count,
            TotalPages = totalPages
        };
    }

    public async Task<AppRole> GetByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var result = await roleManager.Roles.FirstOrDefaultAsync(a=>a.Id==id)
            ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Role));
        return result;
    }

    public async Task<bool> Create(CreateRoleDto model)
    {
        var role = new AppRole()
        {
            Id = Guid.NewGuid().ToString(),
            Name = model.Name,
            NormalizedName = model.Name.ToUpper(),
            RoleModel = model.Role
        };
      var result =  await roleManager.CreateAsync(role);
      return result.Succeeded;
    }

    public async Task<bool> Update(UpdateRoleDto model)
    {
        var result = await roleManager.Roles.FirstOrDefaultAsync(a=>a.Id==model.id)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Role));
        result.Name = model.name;
        result.NormalizedName = model.name.ToUpper();
        result.RoleModel = model.Role;
        var results =  await roleManager.UpdateAsync(result);
        return results.Succeeded;
    }

    public async Task<bool> Delete(string id)
    {
         if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
         var result = await roleManager.Roles.FirstOrDefaultAsync(a=>a.Id==id)
                      ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Role));

         var results =  await roleManager.DeleteAsync(result);
         return results.Succeeded;
    }
}