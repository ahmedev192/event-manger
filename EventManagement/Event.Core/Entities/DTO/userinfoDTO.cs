using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class userinfoDTO
    {
        [Key]
        public long infoid { get; set; }
        public string compcode { get; set; }
        public string compname { get; set; }
        public string compaddr { get; set; }
        public string compcity { get; set; }
        public long? compzip { get; set; }
        public string compstate { get; set; }
        public string compcontry { get; set; }
        public string compphone { get; set; }
        public long? compmobile1 { get; set; }
        public long? compmobile2 { get; set; }
        public string compemail { get; set; }
        public string compweb { get; set; }
        public string compgstno { get; set; }
        public string comppanno { get; set; }
        public string headerimage { get; set; }
        public string footerimage { get; set; }

        public string headerimagepath { get; set; }
        public string footerimagepath { get; set; }
    }

    public class userinfophotodtos
    {
        public double id { get; set; }
        public string headerimage { get; set; }
        public string footerimage { get; set; }
    }

}
