using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EventMasterService.core.Entities
{
    public class lookupmaster
    {
        [Key]
        public long id { get; set; }
        public string fieldname { get; set; }
        public string fieldvalue { get; set; }

    }
}
