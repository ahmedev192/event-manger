using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Event.Core.Entities.DTO;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using EventPortal.Manager;
using System.Net.Http;
using System.Net;
using Event.Core.Entities.Enums;
using Event.Controllers;

namespace EventPortal.Controllers
{
    public class CenStateController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<statemasterDTO> cm = new CenCommonManager<statemasterDTO>();

        public CenStateController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "State/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmstatemaster).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index(string id)
        {
            try
            {
                //Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("List", "CenState");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "CenState");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "CenState");
                }

                statemasterDTO roleDTO = new statemasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        roleDTO = JsonConvert.DeserializeObject<statemasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                if (id == null)
                {
                    roleDTO.recstatus = "Active";
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("countrymaster,recstatus", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.country = commoncomboDTO.countrymaster;
                    ViewBag.recstatus = commoncomboDTO.recstatus;
                }

                return View(roleDTO);
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> Index(statemasterDTO dTO)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(dTO.statecode))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("State Code Required.");
                    }
                    else if (string.IsNullOrEmpty(dTO.statename))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("State Name Required.");
                    }
                    else if (dTO.countryid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Country Name Required.");
                    }
                    else if (string.IsNullOrEmpty(dTO.recstatus))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Status Required.");
                    }
                    else
                    {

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
                return Json(Event.Core.Resources.EventPortal.error_message);
            }
        }

        public async Task<IActionResult> List()
        {

            usergrouprightsDTO rights = await checkRights();
            if (rights == null)
                return RedirectToAction("Index", "Master");
            else
            {
                if (rights.addrights == false && rights.editrights == false && rights.deleterights == false && rights.exportrights == false && rights.viewrights == false)
                    return RedirectToAction("Index", "Master");
            }

            List<statemasterlist> roleDTO = new List<statemasterlist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<statemasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<statemasterlist>>(resmod.details.ToString());
                roleDTO = obj.ToList();
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
            }
            return View(roleDTO);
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

    }
}
