using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace aparatura.data.Context
{
    public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser, AppRole, string>(options)
    {


        public DbSet<About> Abouts { get; set; }
        public DbSet<Brands> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactPhone> ContactPhones { get; set; }
        public DbSet<ContactEmail> ContactEmails { get; set; }
        public DbSet<ContactLocation> ContactLocations { get; set; }
        public DbSet<DisplayValue> DisplayValues { get; set; }
        public DbSet<Feature> Features { get; set; }
        
        public DbSet<Header> Headers { get; set; }
        public DbSet<HeaderAnimasiya> HeaderAnimasiyas { get; set; }
        
        public DbSet<HeaderButton> HeaderButtons { get; set; }
        public DbSet<Info> Infos { get; set; }
        public DbSet<LegalDocument> LegalDocuments { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageView> MessageViews { get; set; }
        public DbSet<MessageValue> MessageValues { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<Social> Socials { get; set; }
        public DbSet<Statistic> Statistics { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
       public DbSet<WhyChoose> WhyChooses { get; set; }
       public DbSet<WhyValue> WhyValues { get; set; }
       public DbSet<WhyValueBrand> WhyValueBrands { get; set; }
        public DbSet<Product> Products { get; set; }    
       public   DbSet<ProductView> ProductViews { get; set; }
        public DbSet<ProductBrand> ProductBrands {  get; set; }
        public DbSet<ProductSubCategory> ProductSubCategories { get; set; } 

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            var entities = ChangeTracker.Entries<BaseEntity>();


            var now = DateTime.UtcNow.ToLocalTime();
            foreach (var entity in entities)
            {
                _ = entity.State switch
                {

                    EntityState.Added => entity.Entity.CreatedAt = now,
                    EntityState.Modified => entity.Entity.UpdatedAt = now,
                    _ => now
                };
            }



            return base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
