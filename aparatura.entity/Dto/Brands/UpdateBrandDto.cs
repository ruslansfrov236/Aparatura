using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed class UpdateBrandDto
    {
        public string Id { get; set; }  
        public string Name { get; set; }
        public string ImageUrl { get; set; }    
        [NotMapped]
        public IFormFile UploadFile { get; set; }
    }
}
