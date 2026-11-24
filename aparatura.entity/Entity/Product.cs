using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        [NotMapped]
        public IFormFile UploadFile { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public string Ceo { get; set; } 
        public  ProductDays Days { get; set; }  
        public List<ProductBrand> ProductBrands { get; set; } = new List<ProductBrand>();
        public List<ProductView> ProductViews { get; set; } = new List<ProductView>();
        public List<ProductSubCategory> ProductSubCategories { get; set; } = new List<ProductSubCategory>();
    }
}
