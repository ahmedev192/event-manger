using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class mstbusinesscategoryDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesscategory { get; set; }
    }
    public class mstbusinesscategorylist
    {
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesscategory { get; set; }
    }
}
