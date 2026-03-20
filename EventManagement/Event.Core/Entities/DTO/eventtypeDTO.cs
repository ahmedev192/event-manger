using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class eventtypeDTO:CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string typename { get; set; }
    }
    public class eventtypelist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string typename { get; set; }
    }

}
