using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class spacetype:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public Guid sectionid { get; set; }
        public Double rawspacecost { get; set; }
        public Double shellspacecost { get; set; }
        public Double packagecost { get; set; }
    }
}
