using EventMasterService.core.DTOS;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class mstbusinesstypeDTO : CommonDTOs
    {
        [Key]
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesstype { get; set; }
    }
    public class mstbusinesstypelist
    {
        public Guid id { get; set; }
        public long code { get; set; }
        public string businesstype { get; set; }
    }
}
