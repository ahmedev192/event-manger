using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using EventMasterService.core.Entities;
using EventMasterService.Service.Interface;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Newtonsoft.Json;
using EventMasterService.core.DTOS;
using System.Threading.Tasks;
using EventMasterService.Core.Entities;

namespace EventMasterService.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService _login;
        public LoginController(ILoginService login)
        {
            _login = login;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult CheckLoginData(string EmailID, string Password, string ClientSecretId)
        {
            var login = new AdminLoginModel { EmailID = EmailID, Password = Password, ClientSecretId = ClientSecretId };
            return CheckLoginDataCore(login);
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public ActionResult CheckLoginDataPost([FromBody] AdminLoginModel login)
        {
            return CheckLoginDataCore(login ?? new AdminLoginModel());
        }

        private ActionResult CheckLoginDataCore(AdminLoginModel login)
        {
            LoginModel logins = new LoginModel();
            try
            {
                AdminAPIRes ph = new AdminAPIRes();
                if (login != null && login.ClientSecretId == "70E4531F-A983-41FC-96C5-72A61D35C44C")
                {
                    logins = _login.GetLoginDetails(login);
                    if (logins.LoginId != Guid.Empty)
                    {
                        var jwt_token = GetToken(logins);
                        if (jwt_token != "")
                        {
                            logins.Token = jwt_token;
                            ph.status = true;
                            ph.msg = "Login Sucess";
                            ph.details = logins;
                        }
                        else
                        {
                            ph.status = false;
                            ph.msg = "Error";
                            ph.details = "Invalid Username or Password";
                        }
                    }
                    else
                    {
                        ph.status = false;
                        ph.msg = "Error";
                        ph.details = "Invalid Username or Password";
                    }
                }
                else
                {
                    ph.status = false;
                    ph.msg = "Error";
                    ph.details = "Invalid Client ID";
                }
                var response = JsonConvert.SerializeObject(ph, Formatting.None,
                           new JsonSerializerSettings()
                           {
                               ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                           });
                return Content(response, "application/json");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet("gettoken")]
        public string GetToken(LoginModel logins)
        {
            string key = "my_secret_key_1234567890_1234567890"; //Secret key which will be used later during validation    
            var issuer = "http://mysite.com";  //normally this will be your site URL    

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //Create a List of Claims, Keep claims name short    
            var permClaims = new List<Claim>();
            permClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            permClaims.Add(new Claim("valid", "1"));
            permClaims.Add(new Claim("loginid", logins.LoginId.ToString()));
            permClaims.Add(new Claim("roleid", logins.RoleId.ToString()));
            permClaims.Add(new Claim("compname", Convert.ToString(logins.compname)));
            permClaims.Add(new Claim("UserName", Convert.ToString(logins.UserId)));

            //Create Security Token object by giving required parameters    
            var token = new JwtSecurityToken(issuer, //Issure    
                            issuer,  //Audience    
                            permClaims,
                            expires: DateTime.Now.AddDays(1),
                            signingCredentials: credentials);
            var jwt_token = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt_token;

        }

        [HttpGet("gettoken")]
        public string GetTokenid(Guid UserId)
        {
            string key = "my_secret_key_12345"; //Secret key which will be used later during validation    
            var issuer = "http://mysite.com";  //normally this will be your site URL    

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //Create a List of Claims, Keep claims name short    
            var permClaims = new List<Claim>();
            permClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            permClaims.Add(new Claim("valid", "1"));
            permClaims.Add(new Claim("userid", UserId.ToString()));
            permClaims.Add(new Claim("tenantid", "11111111-1111-1111-1111-111111111111"));

            //Create Security Token object by giving required parameters    
            var token = new JwtSecurityToken(issuer, //Issure    
                            issuer,  //Audience    
                            permClaims,
                            expires: DateTime.Now.AddDays(1),
                            signingCredentials: credentials);
            var jwt_token = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt_token;

        }

    }
}
