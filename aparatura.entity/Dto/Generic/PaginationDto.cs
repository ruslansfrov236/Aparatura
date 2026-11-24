using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto.Generic
{
    public class PaginationDto<T>
    {
        public List<T> Items { get; set; } = [];
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
