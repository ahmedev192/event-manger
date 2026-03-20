using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMasterService.core.DTOS
{
    public class CommonDTOs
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

    public class AdminAPIRes
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public object details { get; set; }
    }

}
