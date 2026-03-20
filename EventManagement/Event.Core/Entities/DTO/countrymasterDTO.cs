using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class countrymasterDTO : CommonDTO
    {
        [Key]
        public Guid countryid { get; set; }
        [Display(Name = "code", ResourceType = typeof(Resources.EventPortal))]
        public string countrycode { get; set; }
        [Display(Name = "countryname", ResourceType = typeof(Resources.EventPortal))]
        public string countryname { get; set; }
        [Display(Name = "recstatus", ResourceType = typeof(Resources.EventPortal))]
        public string recstatus { get; set; }
    }
    public class countrymasterlist
    {
        public Guid countryid { get; set; }
        public string countrycode { get; set; }
        public string countryname { get; set; }
        public string recstatus { get; set; }
    }
}
