using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto.Generic
{
    public sealed record ErrorMessage(int statusCode, string title, string message);
    
}
