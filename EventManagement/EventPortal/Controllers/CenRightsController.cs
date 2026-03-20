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
    public class CenRightsController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<usergrouprightsDTO> cm = new CenCommonManager<usergrouprightsDTO>();

        public CenRightsController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "UserGroupRights/";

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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmusergrouprights).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                //Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("Index", "Master");
                else
                {
                    if (rights.editrights == false)
                        return RedirectToAction("Index", "Master");
                }

                //To retrieve all forms
                HttpResponseMessage forms_response = (HttpResponseMessage)await cm.AllFormsList(ServiceApiURL, token);
                string formsapiResponse = await forms_response.Content.ReadAsStringAsync();
                ResponseModel formsresmod = JsonConvert.DeserializeObject<ResponseModel>(formsapiResponse);
                if (formsresmod.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    IEnumerable<rightsDTO> formsDTO = JsonConvert.DeserializeObject<IEnumerable<rightsDTO>>(formsresmod.details.ToString());
                    ViewBag.forms = formsDTO.ToList();
                }

                //To Fill Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("usergroupmaster,", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.role = commoncomboDTO.usergroupmaster;
                }

                return View();
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> Index(List<usergrouprightsDTO> dTO1)
        {
            try
            {
                usergrouprightsDTO dTO = new usergrouprightsDTO();
                dTO.rightslist = dTO1;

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
                    return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        public async Task<PartialViewResult> RightsPartial(string roleid)
        {

            usergrouprightsDTO rights = new usergrouprightsDTO();
            if (!String.IsNullOrEmpty(roleid))
            {
                //To Retrieve Rights according to Role
                HttpResponseMessage role_rights_response = (HttpResponseMessage)await cm.GetById(roleid.ToString(), ServiceApiURL, token);
                string rolerightsapiResponse = await role_rights_response.Content.ReadAsStringAsync();
                ResponseModel rolerightsresmod = JsonConvert.DeserializeObject<ResponseModel>(rolerightsapiResponse);
                if (rolerightsresmod.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    IEnumerable<usergrouprightsDTO> rolerightsDTO = JsonConvert.DeserializeObject<IEnumerable<usergrouprightsDTO>>(rolerightsresmod.details.ToString());
                    rights.rightslist = rolerightsDTO.ToList();
                }
            }

            //To retrieve all forms
            HttpResponseMessage forms_response = (HttpResponseMessage)await cm.AllFormsList(ServiceApiURL, token);
            string formsapiResponse = await forms_response.Content.ReadAsStringAsync();
            ResponseModel formsresmod = JsonConvert.DeserializeObject<ResponseModel>(formsapiResponse);
            if (formsresmod.status)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                IEnumerable<rightsDTO> formsDTO = JsonConvert.DeserializeObject<IEnumerable<rightsDTO>>(formsresmod.details.ToString());
                ViewBag.forms = formsDTO.ToList();
            }

            //To Fill Combo
            HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("usergroupmaster,", ServiceURL, token);
            string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
            ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
            if (resmodcombo.status)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                ViewBag.role = commoncomboDTO.usergroupmaster;
            }

            return PartialView("_Rights", rights);
        }

    }
}
