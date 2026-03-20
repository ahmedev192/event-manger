using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class stallareaDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string area { get; set; }
    }
    public class stallarealist
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string area { get; set; }
    }
}
