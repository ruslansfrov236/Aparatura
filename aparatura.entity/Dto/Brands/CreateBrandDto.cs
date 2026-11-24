using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed class CreateBrandDto
    {
        public string Name { get; set; } = null!;
        [NotMapped]
        public IFormFile UploadFile { get; set; } = null!;
    }
}
