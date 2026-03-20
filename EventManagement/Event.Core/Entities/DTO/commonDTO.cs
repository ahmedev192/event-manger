using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class dashboarddto
    {
        public long eventcnt { get; set; }
        public long clientcnt { get; set; }
        public double recamt { get; set; }
        public double pendamt { get; set; }
    }
}
