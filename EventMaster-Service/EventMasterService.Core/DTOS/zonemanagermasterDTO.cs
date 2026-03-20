using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class zonemanagermasterDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string personname { get; set; }
        public string contactno { get; set; }
        public string emailid { get; set; }
        public string recstatus { get; set; }
    }
    public class zonemanagermasterlist
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string personname { get; set; }
        public string contactno { get; set; }
        public string emailid { get; set; }
        public string recstatus { get; set; }
    }
}
