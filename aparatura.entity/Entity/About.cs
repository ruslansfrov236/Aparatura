using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class About:BaseEntity
    {
        public string Title { get; set; }= null!;

        public string Content { get; set; } = null!;
        public string Description { get; set; }= null!;
        public string ImageUrl { get; set; }

        [NotMapped]
        public IFormFile UploadFile { get; set; }  = null!;

       
    }
}
