using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed record CreateFeatureDto(string iconUrl , string title , Guid HeaderId);
    public sealed record UpdateFeatureDto(string id,string iconUrl , string title , Guid HeaderId);
}
