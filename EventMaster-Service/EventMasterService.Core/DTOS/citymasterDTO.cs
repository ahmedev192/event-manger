using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class citymasterDTO:CommonDTOs
    {
        [Key]
        public Guid cityid { get; set; }
        public string citycode { get; set; }
        public string cityname { get; set; }
        public Guid countryid { get; set; }
        public Guid stateid { get; set; }
        public string recstatus { get; set; }
        public string statename { get; set; }
        public string countryname { get; set; }
    }
    public class citymasterlist
    {
        public Guid cityid { get; set; }
        public string citycode { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string countryname { get; set; }
        public string recstatus { get; set; }
    }
}
