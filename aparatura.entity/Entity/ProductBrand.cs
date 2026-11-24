using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class ProductBrand:BaseEntity
    {
        public Guid ProductId { get; set; }

        public Product Product { get; set; }

        public Brands Brand { get; set; }
        public Guid BrandId { get; set; }

        [NotMapped]
        public DateTime DeletedAt { get; set; }
        [NotMapped]
        public bool IsDeleted { get; set; }
    }
}
