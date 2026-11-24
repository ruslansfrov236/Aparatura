using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed class UpdateHeaderDto
    {
        public string Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; } 
        public string? Description { get; set; } 

        public string? BackgroundImageUrl { get; set; } 
        public string? ImageUrl { get; set; } 
        [NotMapped]
        public IFormFile? UploadBackgroundImage { get; set; }
        [NotMapped]
        public IFormFile? UploadFile { get; set; }
    }
}
