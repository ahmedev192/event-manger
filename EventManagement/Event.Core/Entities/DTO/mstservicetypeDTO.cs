using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class mstservicetypeDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string servicetype { get; set; }
    }
    public class mstservicetypelist
    {
        public Guid id { get; set; }
        public long code { get; set; }
        public string servicetype { get; set; }
    }
}
