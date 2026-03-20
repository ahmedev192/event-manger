using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class rights
    {
        [Key]
        public long rightsid { get; set; }
        public string rightsname { get; set; }
        public string modulename { get; set; }
    }
}
