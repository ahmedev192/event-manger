using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
 
namespace Event.Core.Entities.DTO
{
    public class citymasterDTO:CommonDTO
    {
        [Key]
        public Guid cityid { get; set; }
        [Display(Name = "code", ResourceType = typeof(Resources.EventPortal))]
        public string citycode { get; set; }
        [Display(Name = "cityname", ResourceType = typeof(Resources.EventPortal))]
        public string cityname { get; set; }
        [Display(Name = "statename", ResourceType = typeof(Resources.EventPortal))]
        public string statename { get; set; }
        [Display(Name = "countryname", ResourceType = typeof(Resources.EventPortal))]
        public string countryname { get; set; }
        [Display(Name = "statename", ResourceType = typeof(Resources.EventPortal))]
        public Guid stateid { get; set; }
        [Display(Name = "countryname", ResourceType = typeof(Resources.EventPortal))]
        public Guid countryid { get; set; }
        [Display(Name = "recstatus", ResourceType = typeof(Resources.EventPortal))]
        public string recstatus { get; set; }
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
