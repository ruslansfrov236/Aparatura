namespace aparatura.entity.Dto
{
   public sealed record CreateSubCategoryDto(
        string name,
        Guid categoryId
    );

    public sealed record UpdateSubCategoryDto(
        string id,
        string name,
        Guid categoryId
    );
}
