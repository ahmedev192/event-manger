using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class citymaster:CommonDTOs
    {
        [Key]
        public Guid cityid { get; set; }
        public string citycode { get; set; }
        public string cityname { get; set; }
        public Guid countryid { get; set; }
        public Guid stateid { get; set; }
        public string recstatus { get; set; }
    }
}
