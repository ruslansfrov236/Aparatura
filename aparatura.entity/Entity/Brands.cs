using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class Brands:BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        [NotMapped]
        public IFormFile UploadFile { get; set; }

        public int Count { get; set; }  

        public List<WhyValueBrand> WhyValueBrands { get; set; }
        public List<ProductBrand> ProductBrands { get; set; }
    }
}
