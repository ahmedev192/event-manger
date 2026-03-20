using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class mstbusinesstypeDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesstype { get; set; }
    }
    public class mstbusinesstypelist
    {
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesstype { get; set; }
    }
}
