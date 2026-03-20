using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class stallmasterDTO : CommonDTO
    {
        [Key]
        public Guid stallid { get; set; }
        public string stallno { get; set; }
        public Guid eventid { get; set; }
        public Guid hallid { get; set; }
        public Guid sectionid { get; set; }
        public string stallsize { get; set; }
        public long stallsize1 { get; set; }
        public long stallsize2 { get; set; }
        public string stalllayout { get; set; }
        public string openfrom { get; set; }
        public string stallimage { get; set; }
        public string sectionname { get; set; }
        public string stallimagepath { get; set; }
    }

    public class stallmasterlist
    {
        public Guid stallid { get; set; }
        public string stallno { get; set; }
        public string eventname { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }
        public string stallsize { get; set; }
        public string stalllayout { get; set; }
    }


    public class stallimagedtos
    {
        public Guid id { get; set; }
        public string stallimage { get; set; }
    }

    public class stallchargedtos
    {
        public Guid stallid { get; set; }
        public Double stallcharges { get; set; }
    }


}
