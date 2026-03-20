using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class stallbooking:CommonDTOs
    {
        [Key]
        public Guid bookingid { get; set; }
        public string bookingcode { get; set; }
        public long bookingcode1 { get; set; }
        public DateTime  bookingdate { get; set; }
        public Guid clientid { get; set; }
        public Guid eventid { get; set; }
        public Guid stallid { get; set; }
        public string sectiontype { get; set; }
        public Double bookingamt { get; set; }
    }
}
