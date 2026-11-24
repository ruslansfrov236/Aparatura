using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity.Consumer
{
    public  class BaseEntity
    {
        public Guid Id { get; set; }    
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; } 
        public bool IsDeleted { get; set; }

    }
}
