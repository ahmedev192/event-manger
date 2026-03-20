using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class hallmasterDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string hallno { get; set; }
    }

    public class hallmasterlist
    {
        public Guid id { get; set; }
        public string code { get; set; }
        public string hallno { get; set; }
    }
}
