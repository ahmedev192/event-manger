using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class mstcategoryDTO:CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }
    public class mstcategorylist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string categoryname { get; set; }
    }
}
