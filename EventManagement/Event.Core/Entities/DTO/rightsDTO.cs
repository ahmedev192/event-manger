using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class rightsDTO
    {
        [Key]
        public Double rightsid { get; set; }
        public string rightsname { get; set; }
        public string modulename { get; set; }
        public string menu { get; set; }
        public string status { get; set; }
        public long webversion { get; set; }
        public string tenantid { get; set; }
        public int infoid { get; set; }
    }
}
