using EventMasterService.core.DTOS;
using System;
using System.ComponentModel.DataAnnotations;

namespace EventMasterService.Core.DTOS
{
    public class usermasterDTO
    {
        [Key]
        public Guid userid { get; set; }
        public string username { get; set; }
        public string useremail { get; set; }
        public string userpwd { get; set; }
        public long? usermobile { get; set; }
        public string userstatus { get; set; }
        public Guid groupid { get; set; }
        public long? syncflg { get; set; }
        public string macid { get; set; }
        public string lockuser { get; set; }
        public bool delflg { get; set; }
        public Guid? delby { get; set; }
        public string usergroupname { get; set; }
    }

    public class ChangePasswordModel
    {
        public Guid userid { get; set; }
        public string username { get; set; }
        public string newpass { get; set; }
        public string confirmpass { get; set; }
    }

    public class userlog
    {
        public string username { get; set; }
        public string usergroup { get; set; }
        public string logindate { get; set; }
        public string logintime{ get; set; }
        public string logoutdate { get; set; }
        public string machinename { get; set; }
        public string userstatus { get; set; }
    }

}
