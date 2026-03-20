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
    public class spacetypeController : CenBaseController
    {

        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<spacetypeDTO> cm = new CenCommonManager<spacetypeDTO>();

        public spacetypeController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "spacetype/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmspacetype).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index(string id)
        {
            try
            {
                ////Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("List", "spacetype");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "spacetype");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "spacetype");
                }

                spacetypeDTO roleDTO = new spacetypeDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        roleDTO = JsonConvert.DeserializeObject<spacetypeDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("section", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.section = commoncomboDTO.section;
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
        public async Task<JsonResult> Index(spacetypeDTO dTO)
        {
            try
            {


                if (ModelState.IsValid)
                {
                    if (dTO.sectionid==Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Section Required.");
                    }
                    else if (dTO.rawspacecost<=0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Raw Space Cost Required.");
                    }
                    else if (dTO.shellspacecost <= 0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Shell Space Cost Required.");
                    }
                    else if (dTO.packagecost <= 0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Package Cost Required.");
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

            List<spacetypelist> roleDTO = new List<spacetypelist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<spacetypelist> obj = JsonConvert.DeserializeObject<IEnumerable<spacetypelist>>(resmod.details.ToString());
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
