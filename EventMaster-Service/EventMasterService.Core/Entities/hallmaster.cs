using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class hallmaster:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public string code { get; set; }
        public string hallno { get; set; }
    }
}
