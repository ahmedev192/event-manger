using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class usergroupmasterDTO : CommonDTO
    {
        [Key]
        public Guid groupid { get; set; }
        [Display(Name = "groupname", ResourceType = typeof(Resources.EventPortal))]
        public long groupno { get; set; }
        [Display(Name = "groupname", ResourceType = typeof(Resources.EventPortal))]
        public string groupname { get; set; }
    }
}
