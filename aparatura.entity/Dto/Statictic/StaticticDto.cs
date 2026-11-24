using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed record CreateStatisticDto(string value, string title, Guid AboutId);
    public sealed record UpdateStatisticDto(string id, string value, string title, Guid AboutId);
}
