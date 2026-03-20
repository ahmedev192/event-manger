using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Event.Core.Entities.DTO;
using Event.Core.model;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EventPortal.Manager;
using static Microsoft.AspNetCore.Razor.Language.TagHelperMetadata;

namespace CetrePortal.Controllers
{
    public class CenLoginController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        public CenLoginController(IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "login/";
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        public IActionResult ResetPassword()
        {
            return View();
        }

        public IActionResult OtpVerify()
        {
            return View();
        }

        public m_loginDTO getAppSettingLoginValues()
        {
            m_loginDTO login = new m_loginDTO();
            login.grant_type = _configuration.GetValue<string>("MySettings:" + "grant_type");
            login.client_id = _configuration.GetValue<string>("MySettings:" + "client_id");
            login.client_secret = _configuration.GetValue<string>("MySettings:" + "client_secret");
            //login.UserUrl = _configuration.GetValue<string>("MySettings:" + "UserUrl");
            return login;
        }

        public async Task<JsonResult> ValidateLogin(string EmailID, string Password)
        {
            LoginModel logins = new LoginModel();
            try
            {
                if (string.IsNullOrEmpty(ServiceApiURL))
                {
                    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    return Json(new { error = "Login service URL is not configured. Check MySettings:MasterUrl in appsettings.json." });
                }

                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
                HttpClient client = new HttpClient(clientHandler);
                HttpResponseMessage response = await client.GetAsync(ServiceApiURL + "CheckLoginData?EmailID=" + Uri.EscapeDataString(EmailID ?? "") + "&Password=" + Uri.EscapeDataString(Password ?? "") + "&ClientSecretId=70E4531F-A983-41FC-96C5-72A61D35C44C");

                if (response.IsSuccessStatusCode)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel roleresmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (roleresmod != null && roleresmod.status && roleresmod.details != null)
                    {
                        string detailsJson = roleresmod.details is string s ? s : JsonConvert.SerializeObject(roleresmod.details);
                        logins = JsonConvert.DeserializeObject<LoginModel>(detailsJson);
                        if (logins == null)
                        {
                            Response.StatusCode = (int)HttpStatusCode.BadRequest;
                            return Json("Invalid Login Credentials");
                        }

                        HttpContext.Session.SetString("token", Convert.ToString(logins.Token));
                        HttpContext.Session.SetString("username", Convert.ToString(logins.Name));
                        HttpContext.Session.SetString("loginname", Convert.ToString(logins.Name));
                        HttpContext.Session.SetString("LoginId", Convert.ToString(logins.LoginId));
                        HttpContext.Session.SetString("roleid", Convert.ToString(logins.RoleId));
                        HttpContext.Session.SetString("compname", Convert.ToString(logins.compname));

                        var constr = _configuration.GetConnectionString("DefaultConnection");
                        GeneralEntity clsgen = new GeneralEntity();
                        Guid userlogidstr_1 = Guid.NewGuid();
                        if (!string.IsNullOrEmpty(constr))
                        {
                            try
                            {
                                string machine_name_1 = Environment.MachineName;
                                object macObj = clsgen.GetMacAddress();
                                string macid_1 = macObj != null ? Convert.ToString(macObj) : "";
                                string sqlstr = "Insert into userlog (userlogid, userid,  logindate, logindatetime, macid, machinename, activeflg) values " +
                                    " ('" + userlogidstr_1 + "', '" + Convert.ToString(logins.LoginId) + "',  " +
                                    " '" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd") + "', " +
                                    " '" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm") + "','" + macid_1.Replace("'", "''") + "','" + machine_name_1.Replace("'", "''") + "','True')";
                                clsgen.executemssqlcommandscalar(sqlstr, constr);
                            }
                            catch
                            {
                                // Log insert is non-fatal; login still succeeds
                            }
                        }
                        HttpContext.Session.SetString("userlogid", clsgen.Null2Str(userlogidstr_1));

                        Response.StatusCode = (int)HttpStatusCode.OK;
                        return Json(logins);
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Invalid Login Credentials");
                    }
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Invalid Login Credentials");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json(new { error = "Login failed.", message = ex.Message });
            }
        }

        public async Task<JsonResult> ValidateUsername(string EmailID)
        {
            LoginModel logins = new LoginModel();
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
            HttpClient client = new HttpClient(clientHandler);
            HttpResponseMessage response = null;
            ApiResponse ph = new ApiResponse();
            response = await client.GetAsync(ServiceApiURL + "CheckEmailID?EmailID=" + EmailID + "&Password=1&ClientSecretId=70E4531F-A983-41FC-96C5-72A61D35C44C");

            if (response.IsSuccessStatusCode)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel roleresmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                if (roleresmod.status)
                {
                    logins = JsonConvert.DeserializeObject<LoginModel>(roleresmod.details.ToString());
                    HttpContext.Session.SetString("LoginId", Convert.ToString(logins.LoginId));
                    ph.status = true;
                    ph.msg = "Login Sucess";
                    ph.details = logins;
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return Json(ph.details);
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Check Email ID");
                }
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Invalid Login Credentials");
            }
        }

        public async Task<JsonResult> ValidateOTP(string OTP)
        {
            LoginModel logins = new LoginModel();
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
            HttpClient client = new HttpClient(clientHandler);
            HttpResponseMessage response = null;
            ApiResponse ph = new ApiResponse();
            response = await client.GetAsync(ServiceApiURL + "CheckOTP?UserId=" + HttpContext.Session.GetString("LoginId") + "&Password=" + OTP + "&ClientSecretId=70E4531F-A983-41FC-96C5-72A61D35C44C");

            if (response.IsSuccessStatusCode)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel roleresmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                if (roleresmod.status)
                {
                    logins = JsonConvert.DeserializeObject<LoginModel>(roleresmod.details.ToString());
                    ph.status = true;
                    ph.msg = "Login Sucess";
                    ph.details = logins;
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return Json(ph.details);
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Invalid OTP");
                }
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Invalid OTP");
            }
        }

        public async Task<JsonResult> ResetPasswordVal(string Password)
        {
            LoginModel logins = new LoginModel();
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
            HttpClient client = new HttpClient(clientHandler);
            HttpResponseMessage response = null;
            ApiResponse ph = new ApiResponse();
            response = await client.GetAsync(ServiceApiURL + "ResetPasswordVal?LoginId=" + HttpContext.Session.GetString("LoginId") + "&Password=" + Password + "&ClientSecretId=70E4531F-A983-41FC-96C5-72A61D35C44C");

            if (response.IsSuccessStatusCode)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel roleresmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                if (roleresmod.status)
                {
                    logins = JsonConvert.DeserializeObject<LoginModel>(roleresmod.details.ToString());
                    ph.status = true;
                    ph.msg = "Login Sucess";
                    ph.details = logins;
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return Json(ph.details);
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(roleresmod.msg);
                }
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Invalid Login Credentials");
            }
        }
        
        [HttpGet]
        public IActionResult Logout()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            string userlogid = HttpContext.Session.GetString("userlogid");
            string userid = HttpContext.Session.GetString("LoginId");

            if(clsgen.Null2Str(userlogid) != "")
            {
                string sqlstr = "Update userlog set logoutdatetime = '" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm") + "', " +
                                " activeflg = 'False' where userlogid = '" + userlogid + "'";
                clsgen.executemssqlcommandscalar(sqlstr, constr);
            }

            HttpContext.Session.Clear();
            //  int BranchIds = HttpContext.Session.GetInt32("BranchId").Value;
            return Redirect("~/CenLogin/Index");
        }
    }
}
