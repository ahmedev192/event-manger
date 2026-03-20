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
    public class eventmasterController : CenBaseController
    {

        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;

        CenCommonManager<eventmasterDTO> cm = new CenCommonManager<eventmasterDTO>();

        public eventmasterController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "eventmaster/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmeventmaster).ToList().FirstOrDefault();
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
                    return RedirectToAction("List", "eventmaster");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "eventmaster");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "eventmaster");
                }

                eventmasterDTO userDTO = new eventmasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        userDTO = JsonConvert.DeserializeObject<eventmasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("citymaster,statemaster,countrymaster,eventtype,eventcategory,hallmaster,invitem,manager,agency, ", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.citymaster = commoncomboDTO.citymaster;
                    ViewBag.statemaster = commoncomboDTO.statemaster;
                    ViewBag.countrymaster = commoncomboDTO.countrymaster;
                    ViewBag.eventcategory = commoncomboDTO.eventcategory;
                    ViewBag.eventtype = commoncomboDTO.eventtype;
                    ViewBag.hallmaster = commoncomboDTO.hallmaster;
                    ViewBag.invitem = commoncomboDTO.invitem;
                    ViewBag.manager = commoncomboDTO.manager;
                    ViewBag.agency = commoncomboDTO.agency;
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
        public async Task<JsonResult> Index(eventmasterDTO dTO)
        {
            try
            {

                if (dTO.eventtype == Guid.Empty)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Event Type Required.");
                }
                else if (dTO.eventcategory == Guid.Empty)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Event Category Required.");
                }
                else if (string.IsNullOrEmpty(dTO.eventname))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Event Name Required.");
                }
                else if (string.IsNullOrEmpty(dTO.eventshname))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Event Short Name Required.");
                }
                else if (string.IsNullOrEmpty(dTO.eventtimezone))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Event Time Zone Required.");
                }
                else if (Convert.ToInt64(dTO.totalstall) == 0)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Total No of Stall Required.");
                }
                else if (dTO.cityid == Guid.Empty)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("City Name Selection Required.");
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

            List<eventmasterlist> userDTO = new List<eventmasterlist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<eventmasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<eventmasterlist>>(resmod.details.ToString());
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

    }
}
