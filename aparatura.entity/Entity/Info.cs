

namespace aparatura.entity.Entity
{
    public sealed class Info:BaseEntity
    {
        public string? Content { get; set; } 
        public string Title { get; set; }  =null!;
        public string Description { get; set; }=null!;  
        public InfoType InfoType { get; set; }
    }
}
