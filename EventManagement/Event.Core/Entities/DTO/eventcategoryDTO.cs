using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class eventcategoryDTO:CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }
    public class eventcategorylist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }
}
