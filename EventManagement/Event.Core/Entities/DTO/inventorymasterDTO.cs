using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class inventorymasterDTO : CommonDTO
    {
        [Key]
        public Guid id { get; set; }
        public string itemcode { get; set; }
        public string itemcategory { get; set; }
        public string itemname { get; set; }
        public long itemlength { get; set; }
        public long itemwidth { get; set; }
        public long paddingsize { get; set; }
        public Double itemprice { get; set; }
        public string itemphoto1 { get; set; }
        public string itemphoto2 { get; set; }
        public string itemphoto1path { get; set; }
        public string itemphoto2path { get; set; }
        public string recstatus { get; set; }
    }
    public class inventorymasterlist
    {
        public Guid id { get; set; }
        public string itemcode { get; set; }
        public string itemcategory { get; set; }
        public string itemname { get; set; }
        public long itemlength { get; set; }
        public long itemwidth { get; set; }
        public long paddingsize { get; set; }
        public Double itemprice { get; set; }
        public string recstatus { get; set; }
    }

    public class invimagedtos
    {
        public Guid id { get; set; }
        public string itemphoto1 { get; set; }
        public string itemphoto2 { get; set; }
    }
}
