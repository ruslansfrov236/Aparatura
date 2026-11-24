using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed record CreateHeaderButtonDto(string title , string url , Guid HeaderId, string iconUrl  );
    public sealed record UpdateHeaderButtonDto(string id,string title, string url, Guid HeaderId,  string iconUrl);

}
