using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class ErrorResponseDTO
    {
        public string message { get; set; }
        public List<ErrorDTO> errors { get; set; }
    }
}
