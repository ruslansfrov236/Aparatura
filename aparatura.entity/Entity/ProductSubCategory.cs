using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class ProductSubCategory:BaseEntity
    {
        public Guid ProductId { get; set; }

        public Product Product { get; set; }

        public SubCategory SubCategory { get; set; }
        public Guid SubCategoryId { get; set; }
        [NotMapped]
        public DateTime DeletedAt { get; set; }
        [NotMapped]
        public bool IsDeleted { get; set; }
    }
}
