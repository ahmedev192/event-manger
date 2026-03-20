using Event.Core.Entities.DTO;
using System;
using System.ComponentModel.DataAnnotations;

namespace Event.Core.Entities
{

    public class patappointment : CommonDTO
    {
        [Key]
        public double appid { get; set; }
        public long appid1 { get; set; }
        public double patid { get; set; }
        public DateTime appdate { get; set; }
        public DateTime apptime { get; set; }
        public string departmentid { get; set; }
        public double doctorid { get; set; }
        public string appointmentfor { get; set; }
        public long? appno { get; set; }
        public string appstatus { get; set; }
        public string bloodpressure { get; set; }
        public double? pulse { get; set; }
        public double? temprature { get; set; }
        public DateTime? sttime { get; set; }
        public DateTime? endtime { get; set; }
        public double? height { get; set; }
        public double? weight { get; set; }
        public double? bmi { get; set; }
        public double? refbyid { get; set; }
        public string visitfor { get; set; }
        public string casetype { get; set; }
        public double? speclid { get; set; }
        public string apptype { get; set; }
        public string Appslottype { get; set; }
        public string patapptype { get; set; }

    }
}
