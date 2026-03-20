using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class statemasterDTO:CommonDTO
    {
        [Key]
        public Guid stateid { get; set; }
        [Display(Name = "code", ResourceType = typeof(Resources.EventPortal))]
        public string statecode { get; set; }
        [Display(Name = "statename", ResourceType = typeof(Resources.EventPortal))]
        public string statename { get; set; }
        [Display(Name = "countryname", ResourceType = typeof(Resources.EventPortal))]
        public string countryname { get; set; }
        [Display(Name = "countryname", ResourceType = typeof(Resources.EventPortal))]
        public Guid countryid { get; set; }
        [Display(Name = "recstatus", ResourceType = typeof(Resources.EventPortal))]
        public string recstatus { get; set; }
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
