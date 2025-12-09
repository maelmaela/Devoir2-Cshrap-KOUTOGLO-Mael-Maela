using System.Collections.Generic;

namespace Devoir2.ViewModels
{
    public class PagedResult<T>
    {
        public IList<T> Items { get; set; } = new List<T>();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
