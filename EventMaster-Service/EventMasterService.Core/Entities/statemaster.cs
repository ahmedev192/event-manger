using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class statemaster : CommonDTOs
    {
        [Key]
        public Guid stateid { get; set; }
        public string statecode { get; set; }
        public string statename { get; set; }
        public Guid countryid { get; set; }
        public string recstatus { get; set; }
    }
}
