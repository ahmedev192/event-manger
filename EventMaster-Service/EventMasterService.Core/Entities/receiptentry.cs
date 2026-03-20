using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class receiptentry:CommonDTOs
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
        public string remarks { get; set; }
    }
}
