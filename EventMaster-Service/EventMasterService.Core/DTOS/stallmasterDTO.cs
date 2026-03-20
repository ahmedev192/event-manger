using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class stallmasterDTO:CommonDTOs
    {
        [Key]
        public Guid stallid { get; set; }
        public string stallno { get; set; }
        public Guid eventid { get; set; }
        public Guid hallid { get; set; }
        public Guid sectionid { get; set; }
        public string stallsize { get; set; }
        public long stallsize1 { get; set; }
        public long stallsize2 { get; set; }
        public string stalllayout { get; set; }
        public string stallimage { get; set; }
    }

    public class stallmasterlist
    {
        public Guid stallid { get; set; }
        public string stallno { get; set; }
        public string eventname { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }
        public string stallsize { get; set; }
        public string stalllayout { get; set; }
    }

}
