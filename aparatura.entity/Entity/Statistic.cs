using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class Statistic:BaseEntity
    {
        public string Value { get; set; }= null!;
        public string Title  { get; set; } = null!;

        public About About { get; set; }    
        public Guid AboutId { get; set; }   
    }
}
