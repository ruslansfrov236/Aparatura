namespace aparatura.entity.Entity;

public sealed class WhyValueBrand:BaseEntity
{
    public Guid BrandId { get; set; }
    public Brands Brand { get; set; }
    public WhyValue WhyValue { get; set; }
    public Guid WhyValueId { get; set; }
}