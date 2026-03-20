using EventMasterService.core.DTOS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EventMasterService.Core.DTOS
{
    public class eventmasterDTO:CommonDTOs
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
        public List<eventhalldtlDTO> halldtl { get; set; }
        public List<eventinvdtlDTO> invdtl { get; set; }
    }

    public class eventhalldtlDTO : CommonDTOs
    {
        [Key]
        public Guid dtlid { get; set; }
        public Guid eventid { get; set; }
        public Guid hallid { get; set; }
        public string hallno { get; set; }
        public string zonename { get; set; }
        public string zonearea { get; set; }
        public Guid zonemanagerid { get; set; }
        public string zonemanager { get; set; }
    }
    
    public class eventinvdtlDTO : CommonDTOs
    {
        [Key]
        public Guid dtlid { get; set; }
        public Guid eventid { get; set; }
        public Guid invid { get; set; }
        public string itemname { get; set; }
        public long noofqty { get; set; }
        public Double itemprice { get; set; }
        public Guid agencyid { get; set; }
        public string agencyname { get; set; }
    }

    public class eventmasterlist
    {
        public Guid eventid { get; set; }
        public string eventcode { get; set; }
        public string eventtype { get; set; }
        public string categoryname { get; set; }
        public string eventname { get; set; }
        public string eventshname { get; set; }
        public string eventdate { get; set; }
        public string eventtime { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string countryname { get; set; }
        public long totalstall { get; set; }
    }
    
    public class eventmasterdtl
    {
        public Guid eventid { get; set; }
        public string eventcode { get; set; }
        public string eventtype { get; set; }
        public string categoryname { get; set; }
        public string eventname { get; set; }
        public string eventshname { get; set; }
        public string eventtimezone { get; set; }
        public string eventdate { get; set; }
        public string eventtime { get; set; }
        public string eventaddr { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string countryname { get; set; }
        public long totalhall { get; set; }
        public long totalstall { get; set; }
        public long totalbooking { get; set; }
        public long totalavail { get; set; }
        public double bookingamt { get; set; }
        public double recamt { get; set; }
        public double pendamt { get; set; }
        public List<eventhalldetail> halldtl { get; set; }
        public List<eventstalldetail> stalldtl { get; set; }
        public List<stallbookinglist> bookdtl { get; set; }
    }

    public class eventhalldetail
    {
        public Guid dtlid { get; set; }
        public Guid eventid { get; set; }
        public Guid hallid { get; set; }
        public string hallno { get; set; }
        public string zonename { get; set; }
        public string zonearea { get; set; }
        public Guid zonemanagerid { get; set; }
        public string zonemanager { get; set; }
    }
    
    public class eventstalldetail
    {
        public Guid stallid { get; set; }
        public string stallno { get; set; }
        public string hallno { get; set; }
        public string sectionname { get; set; }
        public string stallsize { get; set; }
        public string stalllayout { get; set; }
    }


}
