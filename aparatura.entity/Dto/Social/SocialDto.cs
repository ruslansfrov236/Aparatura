using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{

    public sealed record CreateSocialDto(string iconUrl , string name, string link  );
    public sealed record UpdateSocialDto(string id, string iconUrl , string name, string link  );
}
