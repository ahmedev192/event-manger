using System;
using System.Collections.Generic;
using System.Text;

namespace Event.Core.model
{
    public class ApiResponse
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public object details { get; set; }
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
