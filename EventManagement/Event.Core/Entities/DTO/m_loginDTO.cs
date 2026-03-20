using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Event.Core.Entities.DTO;

namespace Event.Core.Entities.DTO
{
    public class m_loginDTO : CommonDTO
    {
        // [Required]
        [Display(Name = "username", ResourceType = typeof(Resources.EventPortal))]
        public string username { get; set; }
        // [Required]
        [Display(Name = "password", ResourceType = typeof(Resources.EventPortal))]
        public string password { get; set; }
        public string otp { get; set; }
        public string grant_type { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string UserUrl { get; set; }
    }

    public class ChangePasswordModel
    {
        public Guid userid { get; set; }
        public string username { get; set; }
        public string newpass { get; set; }
        public string confirmpass { get; set; }
    }
}
