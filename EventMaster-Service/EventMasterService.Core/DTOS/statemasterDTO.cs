using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class statemasterDTO:CommonDTOs
    {
        [Key]
        public Guid stateid { get; set; }
        public string statecode { get; set; }
        public string statename { get; set; }
        public Guid countryid { get; set; }
        public string recstatus { get; set; }
        public string countryname { get; set; }
    }
    public class statemasterlist
    {
        public Guid stateid { get; set; }
        public string statecode { get; set; }
        public string statename { get; set; }
        public string countryname { get; set; }
        public string recstatus { get; set; }
    }
}
