using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public class SubCategory:BaseEntity
    {
        public string Name { get; set; }
        public Guid CategoryId { get; set; }

        public Category Category { get; set; }
        public List<ProductSubCategory> ProductSubCategories { get; set; } = new List<ProductSubCategory>();
    }
}
