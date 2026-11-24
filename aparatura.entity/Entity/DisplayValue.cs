namespace aparatura.entity.Entity;

public class DisplayValue:BaseEntity
{
   public string Title { get; set; } = null!;
   public string Value { get; set; } = null!;
   public DisplayValueType DisplayValueType { get; set; }
}