using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class usergroupmasterDTO : CommonDTOs
    {
        [Key]
        public Guid groupid { get; set; }
        public long groupno { get; set; }
        public string groupname { get; set; }
    }
}
