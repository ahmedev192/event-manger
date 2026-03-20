using Event.Controllers;
using Event.Core.Entities.DTO;
using Event.Core.Entities.Enums;
using EventPortal.Manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace EventPortal.Controllers
{
    public class CenUserController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;

        CenCommonManager<usermasterDTO> cm = new CenCommonManager<usermasterDTO>();

        public CenUserController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "UserMaster/";
        }

        [HttpGet]
        public async Task<usergrouprightsDTO> checkRights()
        {
            string roleid = GetTokenValue("roleid");
            usergrouprightsDTO rights = new usergrouprightsDTO();
            if (!String.IsNullOrEmpty(roleid))
            {
                //To Retrieve Rights according to Role
                HttpResponseMessage role_rights_response = (HttpResponseMessage)await cm.GetById(roleid.ToString(), _configuration.GetValue<string>("MySettings:MasterUrl") + "UserGroupRights/", token);
                string rolerightsapiResponse = await role_rights_response.Content.ReadAsStringAsync();
                ResponseModel rolerightsresmod = JsonConvert.DeserializeObject<ResponseModel>(rolerightsapiResponse);
                if (rolerightsresmod.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    IEnumerable<usergrouprightsDTO> rolerightsDTO = JsonConvert.DeserializeObject<IEnumerable<usergrouprightsDTO>>(rolerightsresmod.details.ToString());
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmusermaster).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index(string id)
        {
            try
            {

                var centreid = Guid.Parse(GetTokenValue("loginid"));

                //Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("List", "CenUser");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "CenUser");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "CenUser");
                }

                usermasterDTO userDTO = new usermasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        userDTO = JsonConvert.DeserializeObject<usermasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }
                else
                {
                    userDTO.userstatus = "Active";
                }

                    //To Fill Centre Combo
                    HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("usergroupmaster,recstatus,", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.role = commoncomboDTO.usergroupmaster;
                    ViewBag.recstatus = commoncomboDTO.recstatus;
                }

                return View(userDTO);
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> Index(usermasterDTO dTO)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (string.IsNullOrEmpty(dTO.username))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("User Name Required.");
                    }
                    else if (dTO.groupid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Group Selection Required.");
                    }
                    else if (string.IsNullOrEmpty(dTO.useremail))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Email Id Required.");
                    }
                    //else if (Convert.ToInt64(dTO.usermobile) == 0)
                    //{
                    //    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    //    return Json("Mobile No Required.");
                    //}
                    else
                    {
                        dTO.userpwd = "12345";

                        HttpResponseMessage response = (HttpResponseMessage)await cm.InsertUpdate(dTO, ServiceApiURL, token);
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);

                        if (resmod.status)
                        {
                            Response.StatusCode = (int)HttpStatusCode.OK;
                            return Json(Event.Core.Resources.EventPortal.success_message);
                        }
                        else
                        {
                            Response.StatusCode = (int)HttpStatusCode.BadRequest;
                            return Json(resmod.details.ToString());
                        }
                    }
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Error");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        public async Task<IActionResult> List()
        {
            //Check User Rights For Direct URL Call
            usergrouprightsDTO rights = await checkRights();
            if (rights == null)
                return RedirectToAction("Index", "Master");
            else
            {
                if (rights.addrights == false && rights.editrights == false && rights.deleterights == false && rights.exportrights == false && rights.viewrights == false)
                    return RedirectToAction("Index", "Master");
            }

            List<usermasterDTO> userDTO = new List<usermasterDTO>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<usermasterDTO> obj = JsonConvert.DeserializeObject<IEnumerable<usermasterDTO>>(resmod.details.ToString());
                userDTO = obj.ToList();
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
            }
            return View(userDTO);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteData(string id)
        {
            try
            {
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(new { Message = Event.Core.Resources.EventPortal.notenoughrights });
                }
                else
                {
                    if (rights.deleterights == false)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(new { Message = Event.Core.Resources.EventPortal.notenoughrights });
                    }
                }

                HttpResponseMessage response = (HttpResponseMessage)await cm.DeleteById(id, ServiceApiURL, token);
                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);

                if (resmod.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return Json(new { Message = "Success" });
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            try
            {
                Guid longid = Guid.Parse( Convert.ToString(GetTokenValue("loginid")));

                ChangePasswordModel chngpwdDTO = new ChangePasswordModel();
                usermasterDTO userDTO = new usermasterDTO();
                if (longid !=Guid.Empty)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(Convert.ToString(longid), ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        userDTO = JsonConvert.DeserializeObject<usermasterDTO>(resmod.details.ToString());

                        chngpwdDTO.userid = userDTO.userid;
                        chngpwdDTO.username = userDTO.username;
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                return View(chngpwdDTO);
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> ChangePassword(ChangePasswordModel dTO)
        {

            try
            {
                CenLoginManager lm = new CenLoginManager();

                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(dTO.newpass))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("New Password can not be blank.");
                    }
                    else if (String.IsNullOrEmpty(dTO.confirmpass))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Confirm Password can not be blank.");
                    }
                    else if (dTO.newpass != dTO.confirmpass)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("New Password and Re Type Password must be same.");
                    }
                    else
                    {
                        HttpResponseMessage response = (HttpResponseMessage)await lm.ChangePassword(Convert.ToString(dTO.userid), dTO.newpass, ServiceApiURL, token);
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);

                        if (resmod.status)
                        {
                            Response.StatusCode = (int)HttpStatusCode.OK;
                            return Json(Event.Core.Resources.EventPortal.success_message);
                        }
                        else
                        {
                            Response.StatusCode = (int)HttpStatusCode.BadRequest;
                            return Json(resmod.msg.ToString());
                        }
                    }
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Error");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        public async Task<IActionResult> UserLog()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> UserLogList(DateTime FromDate, DateTime ToDate)
        {
            ////ToDate = ToDate.AddDays(1);
            ToDate = ToDate;
            var endDate = Convert.ToDateTime(ToDate);


            List<userlog> roleDTO = new List<userlog>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreDatewise(FromDate, endDate, ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<userlog> obj = JsonConvert.DeserializeObject<IEnumerable<userlog>>(resmod.details.ToString());
                roleDTO = obj.ToList();
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
            }

            return Json(new { data = roleDTO });
        }

    }
}
