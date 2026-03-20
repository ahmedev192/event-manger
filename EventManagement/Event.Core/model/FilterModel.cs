using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.model
{
    public class FilterModel
    { 
        public string OrderBy { get; set; } = string.Empty;

        public string Direction { get; set; } = "asc";

        public int Page { get; set; } = 0;

        public int PerPage { get; set; } = 0;

        public string searchColumns { get; set; } = string.Empty;

        public string searchValue { get; set; } = string.Empty;

        public static FilterModel CreateDefault()
        {
            return new FilterModel();
        }    
    }
}
