using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class ErrorDTO
    {
        public string Field { get; set; }

        public string Message { get; set; }

        public string Trace { get; set; }
    }
}
