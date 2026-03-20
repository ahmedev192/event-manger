using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventMasterService.Core.Entities
{
    public class eventmaster:CommonDTOs
    {
        [Key]
        public Guid eventid { get; set; }
        public string eventcode { get; set; }
        public Guid eventtype { get; set; }
        public Guid eventcategory { get; set; }
        public string eventname { get; set; }
        public string eventshname { get; set; }
        public string eventtimezone { get; set; }
        public DateTime eventstartdate { get; set; }
        public DateTime eventenddate { get; set; }
        public DateTime eventstarttime { get; set; }
        public DateTime eventendtime { get; set; }
        public string eventaddr { get; set; }
        public Guid cityid { get; set; }
        public Guid stateid { get; set; }
        public Guid countryid { get; set; }
        public long totalstall { get; set; }
        public List<eventhalldtl> halldtl { get; set; }
        public List<eventinvdtl> invdtl { get; set; }
    }

    public class eventhalldtl : CommonDTOs
    {
        [Key]
        public Guid dtlid { get; set; }
        public Guid eventid { get; set; }
        public Guid hallid { get; set; }
        public string zonename { get; set; }
        public string zonearea { get; set; }
        public Guid zonemanagerid { get; set; }
    }

    public class eventinvdtl : CommonDTOs
    {
        [Key]
        public Guid dtlid { get; set; }
        public Guid eventid { get; set; }
        public Guid invid { get; set; }
        public long noofqty { get; set; }
        public Double itemprice { get; set; }
        public Guid agencyid { get; set; }
    }

}
