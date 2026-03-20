using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class spacetypeDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public Guid sectionid { get; set; }
        public Double rawspacecost { get; set; }
        public Double shellspacecost { get; set; }
        public Double packagecost { get; set; }
    }
    public class spacetypelist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string sectionname { get; set; }
        public Double rawspacecost { get; set; }
        public Double shellspacecost { get; set; }
        public Double packagecost { get; set; }
    }
}
