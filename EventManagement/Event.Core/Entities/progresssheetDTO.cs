using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities
{
    public class progresssheetDTO:CommonDTO
    {
        [Key]
        public Double entryid { get; set; }
        public long entryid1 { get; set; }
        public long entrycode { get; set; }
        public DateTime entrydatetime { get; set; }
        public Double patid { get; set; }
        public Double admissionid { get; set; }
        public Double doctorid { get; set; }
        public long painscore { get; set; }
        public string diagnosis { get; set; }
        public string chiefcomplaints { get; set; }
        public string bpval { get; set; }
        public string spo2val { get; set; }
        public string pulseval { get; set; }
        public string tempval { get; set; }
        public string rrval { get; set; }
        public string advice { get; set; }
        public string qbval { get; set; }
        public string qdval { get; set; }
        public string heparinval { get; set; }
        public string ultrafiltration { get; set; }
        public string hoursval { get; set; }
        public string drugallergy { get; set; }
        public string drugallergydtl { get; set; }
        public string patname { get; set; }

    }

    public class progresssheetlist
    {
        public string entryid { get; set; }
        public string entrycode { get; set; }
        public string entrydatetime { get; set; }
        public string uhid { get; set; }
        public string drugallergydtl { get; set; }
        public string patientname { get; set; }
        public string admissionno { get; set; }
        public string wardname { get; set; }
        public string staffname { get; set; }

    }

}
