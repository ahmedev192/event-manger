using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class DeleteDTO
    {
        public Guid id { get; set; }
        public string del_ip { get; set; }
    }
    public class PrintReportDTO
    {
        public string RptName_1 { get; set; }
        public string ModuleId_1 { get; set; }
        public string ModuleName_1 { get; set; }
    }
    public class TotalSalesReportDTO
    {
        public string RptName_1 { get; set; }
        public DateTime fromdate { get; set; }
        public DateTime todate { get; set; }
        public string casetype { get; set; }
        public string paymenttype { get; set; }
    }
}
