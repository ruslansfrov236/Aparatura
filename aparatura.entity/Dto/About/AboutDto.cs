using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed record CreateAboutDto(
        string Title,
         string Content,
        string Description,
        IFormFile UploadFile);

    public sealed record UpdateAboutDto(string id, string Title, string Content,
        string Description,
        string ImageUrl,
         IFormFile UploadFile);
}
