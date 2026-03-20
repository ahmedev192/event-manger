using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class countrymaster : CommonDTOs
    {
        [Key]
        public Guid countryid { get; set; }
        public string countrycode { get; set; }
        public string countryname { get; set; }
        public string recstatus { get; set; }
    }
}
