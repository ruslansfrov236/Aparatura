namespace aparatura.entity.Entity;

public sealed class WhyValue:BaseEntity
{
   
    public string Value { get; set; }
    public string Name { get; set; }
    public List<WhyValueBrand> WhyValueBrand { get; set; }
}