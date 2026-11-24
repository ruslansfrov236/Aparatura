using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class HeaderButton:BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string IconUrl { get; set; } = null!;
        public Header? Header { get; set; }

        public Guid HeaderId { get; set; }
    }
}
