using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class usergrouprightsDTO:CommonDTO
    {
        [Key]
        public Guid urightsid { get; set; }
        public Guid groupid { get; set; }
        public long rightsid { get; set; }
        public bool addrights { get; set; }
        public bool editrights { get; set; }
        public bool deleterights { get; set; }
        public bool printrights { get; set; }
        public bool exportrights { get; set; }
        public bool viewrights { get; set; }

        public List<usergrouprightsDTO> rightslist { get; set; }

        public string rightsname { get; set; }
        public string modulename { get; set; }
        [Display(Name = "groupname", ResourceType = typeof(Resources.EventPortal))]
        public string groupname { get; set; }
    }
}
