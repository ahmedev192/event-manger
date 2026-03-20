using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Core.Entities
{
    public class AdminLoginModel
    {
        public string ClientSecretId { get; set; }
        public string EmailID { get; set; }
        public string Password { get; set; }
    }

    public class LoginModel
    {
        public Guid LoginId { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public Guid RoleId { get; set; }
        public string Token { get; set; }
        public string Password { get; set; }
        public string compname { get; set; }

    }

}
