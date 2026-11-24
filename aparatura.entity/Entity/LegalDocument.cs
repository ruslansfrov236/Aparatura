using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class LegalDocument:BaseEntity    
    {
        public string Title { get; set; } =null!;
        public string Content { get; set; } = null!;
        public LegalDocumentType LegalDocumentType { get; set; }
    }
}
