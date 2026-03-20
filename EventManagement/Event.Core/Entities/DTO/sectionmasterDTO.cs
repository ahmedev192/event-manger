using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class sectionmasterDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string sectionname { get; set; }
        public float rawspacerate { get; set; }
        public float shellspacerate { get; set; }
        public float packagespacerate { get; set; }
    }
    public class sectionmasterlist
    {
        public Guid id { get; set; }
        public long code { get; set; }
        public string sectionname { get; set; }
        public float rawspacerate { get; set; }
        public float shellspacerate { get; set; }
        public float packagespacerate { get; set; }
    }
}
