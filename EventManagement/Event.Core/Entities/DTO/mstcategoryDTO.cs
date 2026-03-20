using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class mstcategoryDTO:CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }
    public class mstcategorylist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }

}
