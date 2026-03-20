using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Event.Core.Entities.enums;

namespace Event.Core.Entities.DTO
{
    public class CommonDTO
    {
        public Guid? addedby { get; set; }
        public DateTime? addeddate { get; set; }
        public Guid? updatedby { get; set; }
        public DateTime? updateddatetime { get; set; }
        public bool delflg { get; set; }
        public DateTime? deldatetime { get; set; }
        public Guid? delby { get; set; }
        public long? syncflg { get; set; }
    }
    public class JqDbRequest
    {
        public JqDbRequest()
        {
            order = new List<JqDbOrder>();
            search = new JqDbSearch();
        }
        public int start { get; set; }
        public int length { get; set; }
        public List<JqDbOrder> order { get; set; }
        public JqDbSearch search { get; set; }
        public string strCode { get; set; }
        public string ipoId { get; set; }
        public int page { get; set; }
    }
    public class JqDbOrder
    {
        public string column { get; set; }
        public string dir { get; set; }
    }
    public class JqDbSearch
    {
        public string value { get; set; }
        public string regex { get; set; }
    }

    public class dashboarddtos
    {
        public long TPatient { get; set; }
        public long TAppointment { get; set; }
        public long SAppointment { get; set; }
        public long CanAppointment { get; set; }
        public long CompAppointment { get; set; }
        public double TInvoice { get; set; }
        public double TCollection { get; set; }
        public double TRefund { get; set; }
        public double TOutstanding { get; set; }
        public long TPrescription { get; set; }
        public string curdate { get; set; }
    }

}
