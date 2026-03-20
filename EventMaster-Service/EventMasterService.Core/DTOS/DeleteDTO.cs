using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.core.DTOS
{
    public class DeleteDTO
    {
        public Guid id { get; set; }
        public string del_ip { get; set; }

        public string delby { get; set; }

    }
}
