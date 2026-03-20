using Event.Core.Entities.DTO;
using System;
using System.ComponentModel.DataAnnotations;

namespace Event.Core.Entities.DTO
{
    public class usermasterDTO
    {
        [Key]
        public Guid userid { get; set; }
        [Display(Name = "username", ResourceType = typeof(Resources.EventPortal))]
        public string username { get; set; }
        [Display(Name = "emailid", ResourceType = typeof(Resources.EventPortal))]
        public string useremail { get; set; }
        [Display(Name = "password", ResourceType = typeof(Resources.EventPortal))]
        public string userpwd { get; set; }
        [Display(Name = "mobileno", ResourceType = typeof(Resources.EventPortal))]
        public long? usermobile { get; set; }
        [Display(Name = "recstatus", ResourceType = typeof(Resources.EventPortal))]
        public string userstatus { get; set; }
        [Display(Name = "groupname", ResourceType = typeof(Resources.EventPortal))]
        public Guid? groupid { get; set; }
        public long? syncflg { get; set; }
        public string macid { get; set; }
        public string lockuser { get; set; }
        public bool delflg { get; set; }
        public Guid? delby { get; set; }
        public string usergroupname { get; set; }
    }

    public class userlog
    {
        public string username { get; set; }
        public string usergroup { get; set; }
        public string logindate { get; set; }
        public string logintime { get; set; }
        public string logoutdate { get; set; }
        public string machinename { get; set; }
        public string userstatus { get; set; }
    }


}
