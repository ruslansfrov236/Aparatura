using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto
{
    public sealed record CreateLegalDocumentDto(string title , string content, LegalDocumentType LegalDocumentType);
    public sealed record UpdateLegalDocumentDto(string id , string title, string content, LegalDocumentType LegalDocumentType);

}
