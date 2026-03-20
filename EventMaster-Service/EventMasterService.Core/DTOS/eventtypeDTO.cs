using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public  class eventtypeDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string typename { get; set; }
    }
    public  class eventtypelist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string typename { get; set; }
    }
}
