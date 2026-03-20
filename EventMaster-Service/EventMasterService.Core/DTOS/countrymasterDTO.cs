using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class countrymasterDTO : CommonDTOs
    {
        [Key]
        public Guid countryid { get; set; }
        public string countrycode { get; set; }
        public string countryname { get; set; }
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
