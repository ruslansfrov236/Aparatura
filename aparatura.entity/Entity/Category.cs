namespace aparatura.entity.Entity
{
    public sealed class Category:BaseEntity
    {

        public string İconUrl { get; set; } = null!;
        public string Name { get; set; }= null!;

        public string Description { get; set; } = null!;
        public int Count { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
        public List<SubCategory> SubCategories { get; set; } = new List<SubCategory>();

    }
}
