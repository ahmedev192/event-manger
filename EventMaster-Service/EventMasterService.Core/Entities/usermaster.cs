using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class usermaster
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
}
