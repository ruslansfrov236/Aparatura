using aparatura.entity.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed class UpdateProductDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        [NotMapped]
        public IFormFile UploadFile { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public string Ceo { get; set; }
        public List<Guid> SubCategoryId { get; set; }
        public List<Guid> BrandsId { get; set; }
        public ProductDays Days { get; set; }
    }
}
