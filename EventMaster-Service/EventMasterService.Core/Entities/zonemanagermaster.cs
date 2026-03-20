using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class zonemanagermaster:CommonDTOs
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
