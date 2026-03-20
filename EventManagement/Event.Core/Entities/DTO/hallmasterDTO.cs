using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class hallmasterDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string hallno { get; set; }
    }

    public class hallmasterlist
    {
        public Guid id { get; set; }
        public string code { get; set; }
        public string hallno { get; set; }
    }
}
