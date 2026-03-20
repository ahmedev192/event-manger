using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class receiptentryDTO : CommonDTO
    {
        [Key]
        public Guid receiptid { get; set; }
        public string receiptcode { get; set; }
        public long receiptcode1 { get; set; }
        public DateTime receiptdate { get; set; }
        public DateTime receipttime { get; set; }
        public Guid bookingid { get; set; }
        public Guid clientid { get; set; }
        public Guid eventid { get; set; }
        public Guid stallid { get; set; }
        public Double receiptamt { get; set; }
        public string paymentmode { get; set; }
        public string transacitonno { get; set; }
        public DateTime transactiondate { get; set; }
        public string bankname { get; set; }
        public string receiptimage { get; set; }
        public string receiptimagepath { get; set; }
        public string remarks { get; set; }
    }

    public class receiptimagedtos
    {
        public Guid id { get; set; }
        public string receiptimage { get; set; }
    }


    public class receiptentrylist
    {
        [Key]
        public Guid receiptid { get; set; }
        public string receiptcode { get; set; }
        public DateTime receiptdate { get; set; }
        public string receiptdt { get; set; }
        public string clientname { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string eventname { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }
        public string stallno { get; set; }
        public Double bookingamt { get; set; }
        public Double receiptamt { get; set; }
        public string paymentmode { get; set; }
    }
}
