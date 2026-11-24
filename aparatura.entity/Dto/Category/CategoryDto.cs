using aparatura.entity.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public record CreateCategoryDto(string iconUrl, string name, string description);

    public record UpdateCategoryDto(string id, string iconUrl, string name, string description);

}
