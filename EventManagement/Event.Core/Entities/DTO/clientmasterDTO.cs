using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class clientmasterDTO : CommonDTO
    {
        [Key]
        public Guid clientid { get; set; }
        public long clientcode { get; set; }
        public string clientname { get; set; }
        public string clientaddr { get; set; }
        public Guid businesstypeid { get; set; }
        public Guid cityid { get; set; }
        public long pincode { get; set; }
        public Guid stateid { get; set; }
        public Guid countryid { get; set; }
        public string phoneno { get; set; }
        public string contactperson { get; set; }
        public string contactno { get; set; }
        public string whatsappno { get; set; }
        public string emailid { get; set; }
        public string website { get; set; }
        public string panno { get; set; }
        public string gstno { get; set; }
        public string gowramember { get; set; }
        public string gowramemberno { get; set; }
        public string clientpassword { get; set; }
        public string executivename { get; set; }
        public string executiveno { get; set; }
        public string landlineno { get; set; }
        public string townname { get; set; }
        public string area { get; set; }
        public string clientdescr { get; set; }
        public string clientlogo { get; set; }
        public string clientlogopath { get; set; }
        public string owneremail { get; set; }
        public string executiveemail { get; set; }
        public bool ownerwhatsapp { get; set; }
        public bool executivewhatsapp { get; set; }

        public List<clientcategoryDTO> detail { get; set; }
    }

    public class clientcategoryDTO : CommonDTO
    {
        [Key]
        public Guid dtlid { get; set; }
        public Guid clientid { get; set; }
        public Guid categoryid { get; set; }
        public string categoryname { get; set; }
    }

    public class clientmasterlist
    {
        public Guid clientid { get; set; }
        public long clientcode { get; set; }
        public string clientname { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string contactperson { get; set; }
        public string contactno { get; set; }
        public string executivename { get; set; }
        public string executiveno { get; set; }
        public string emailid { get; set; }
        public string website { get; set; }
    }
}

public class clientimagedtos
{
    public Guid id { get; set; }
    public string clientlogo { get; set; }
}
