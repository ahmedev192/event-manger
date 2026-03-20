using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class agencymasterDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string agencyname { get; set; }
        public string address { get; set; }
        public string townname { get; set; }
        public string area { get; set; }
        public Guid cityid { get; set; }
        public long pincode { get; set; }
        public Guid stateid { get; set; }
        public Guid countryid { get; set; }
        public Guid servicetypeid { get; set; }
        public string contactperson { get; set; }
        public string contpermobile { get; set; }
        public string contactno { get; set; }
        public string emailid { get; set; }
        public string website { get; set; }
    }
    public class agencymasterlist
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string agencyname { get; set; }
        public string contactperson { get; set; }
        public string area { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string contactno { get; set; }
        public string emailid { get; set; }
        public string website { get; set; }
    }
}
