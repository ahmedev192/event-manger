using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class usergrouprights:CommonDTOs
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
    }
}
