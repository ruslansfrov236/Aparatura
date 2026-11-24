using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Entity
{
    public sealed class Feature: BaseEntity 
    {

        public string IconUrl { get; set; }     
        public string Title { get; set; }
      
        public Header Header { get; set; }  
        public Guid HeaderId { get; set; }  

    }
}
