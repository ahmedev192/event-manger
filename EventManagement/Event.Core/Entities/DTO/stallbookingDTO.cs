using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class stallbookingDTO : CommonDTO
    {
        [Key]
        public Guid bookingid { get; set; }
        public string bookingcode { get; set; }
        public long bookingcode1 { get; set; }
        public DateTime bookingdate { get; set; }
        public Guid clientid { get; set; }
        public Guid eventid { get; set; }
        public Guid stallid { get; set; }
        public string sectiontype { get; set; }
        public Double bookingamt { get; set; }

        public string clientname { get; set; }
        public string contactperson { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }

        public string eventname { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }

        public string stallno { get; set; }
        public string area { get; set; }

        public Double receiptamt { get; set; }
        public Double pendamt { get; set; }
        public string openfrom { get; set; }

    }

    public class stallbookinglist
    {
        public Guid bookingid { get; set; }
        public string bookingcode { get; set; }
        public DateTime bookingdate { get; set; }
        public string bookingdt { get; set; }
        public string clientname { get; set; }
        public string contactperson { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string eventname { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }
        public string stallno { get; set; }
        public string area { get; set; }
        public Double bookingamt { get; set; }
        public Double receiptamt { get; set; }
        public Double pendamt { get; set; }

    }

}
