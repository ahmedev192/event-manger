using Event.Controllers;
using Event.Core.Entities.DTO;
using Event.Core.Entities.Enums;
using EventPortal.Manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace EventPortal.Controllers
{
    public class EventDashboardController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<eventmasterDTO> cm = new CenCommonManager<eventmasterDTO>();

        public EventDashboardController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "eventmaster/";
        }

        public async Task<IActionResult> Index(string id)
        {

            eventmasterdtl model = new eventmasterdtl();

            if(!String.IsNullOrEmpty(id))
            {
                model.eventid= Guid.Parse(id);
            }

            //To Fill Centre Combo
            HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("eventmaster,", ServiceURL, token);
            string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
            ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
            if (resmodcombo.status)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                ViewBag.eventmaster = commoncomboDTO.eventmaster;
            }

            return View(model);
        }


        [HttpGet]
        public async Task<eventmasterdtl> GetEventDetails(string eventid)
        {

            eventmasterdtl roleDTO = new eventmasterdtl();
            HttpResponseMessage response = (HttpResponseMessage)await cm.GetByDetailId(eventid, ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                eventmasterdtl obj = JsonConvert.DeserializeObject<eventmasterdtl>(resmod.details.ToString());
                roleDTO = obj;
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
            }

            return roleDTO;
        }


    }
}
