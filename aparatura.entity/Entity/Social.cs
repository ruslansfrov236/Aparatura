using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class Social:BaseEntity
    {
        public string IconUrl { get; set; } = null!;
        public string Link { get; set; } = null!;
        public string Name { get; set; } = null!;   
    }
}
