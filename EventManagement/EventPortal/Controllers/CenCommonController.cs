using Event.Controllers;
using Event.Core.Entities.DTO;
using EventPortal.Manager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventPortal.Controllers
{
    public class CenCommonController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        CenOPDManager clim = new CenOPDManager();

        public CenCommonController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string getAppSettingValues(string key)
        {
            return _configuration.GetValue<string>("MySettings:" + key);
        }

        public m_loginDTO getAppSettingLoginValues()
        {
            m_loginDTO login = new m_loginDTO();
            login.grant_type = _configuration.GetValue<string>("MySettings:" + "grant_type");
            login.client_id = _configuration.GetValue<string>("MySettings:" + "client_id");
            login.client_secret = _configuration.GetValue<string>("MySettings:" + "client_secret");
            login.UserUrl = _configuration.GetValue<string>("MySettings:" + "UserUrl");
            return login;
        }

        public async Task<citymasterDTO> GetStateByCity(Guid cityid)
        {
            citymasterDTO cityDTO = new citymasterDTO();
            try
            {
                if (cityid != Guid.Empty)
                {
                    CenCommonManager<citymasterDTO> cm = new CenCommonManager<citymasterDTO>();
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(cityid.ToString(), _configuration.GetValue<string>("MySettings:MasterUrl") + "city/", token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        cityDTO = JsonConvert.DeserializeObject<citymasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return cityDTO;
        }
        
        public async Task<stallmasterDTO> GetStallById(Guid stallid)
        {
            stallmasterDTO cityDTO = new stallmasterDTO();

            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                if (stallid != Guid.Empty)
                {
                    CenCommonManager<stallmasterDTO> cm = new CenCommonManager<stallmasterDTO>();
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(stallid.ToString(), _configuration.GetValue<string>("MySettings:MasterUrl") + "stallmaster/", token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        cityDTO = JsonConvert.DeserializeObject<stallmasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    }

                    cityDTO.sectionname = "";
                    sqlstr = "";
                    sqlstr = " select sectionname from sectionmaster where id='" + cityDTO.sectionid + "' ";
                    dt = clsgen.FillDataTable(sqlstr, "sec", constr);
                    if(dt.Rows.Count>0)
                    {
                        cityDTO.sectionname = clsgen.Null2Str(dt.Rows[0]["sectionname"]);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return cityDTO;
        }
        
        public async Task<stallchargedtos> GetStallCharges(Guid stallid, string sectiontype)
        {
            stallchargedtos obj = new stallchargedtos();

            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                if (stallid != Guid.Empty)
                {

                    sqlstr = "";
                    sqlstr = " select * from sectionmaster where id in (select sectionid from stallmaster where stallid ='" + stallid + "') ";
                    dt= clsgen.FillDataTable(sqlstr, "sec", constr);    
                    if(dt.Rows.Count>0)
                    {
                        obj.stallid = stallid;

                        if (sectiontype == "Raw Space") { obj.stallcharges = clsgen.Null2Dbl(dt.Rows[0]["rawspacerate"]); }
                        if (sectiontype == "Shell Space") { obj.stallcharges = clsgen.Null2Dbl(dt.Rows[0]["shellspacerate"]); }
                        if (sectiontype == "Package Space") { obj.stallcharges = clsgen.Null2Dbl(dt.Rows[0]["packagespacerate"]); }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return obj;
        }
        
        public async Task<List<stallmasterlist>> GetStallByEvent(Guid eventid, Guid bookingid)
        {
            List<stallmasterlist> cityDTO = new List<stallmasterlist>();
            try
            {
                if (eventid != Guid.Empty)
                {
                    CenCommonManager<stallmasterlist> cm = new CenCommonManager<stallmasterlist>();

                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetStallByEvent(eventid.ToString(), bookingid.ToString(), _configuration.GetValue<string>("MySettings:MasterUrl") + "stallmaster/", token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        IEnumerable<stallmasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<stallmasterlist>>(resmod.details.ToString());
                        cityDTO = obj.ToList();
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return cityDTO;
        }

        public async Task<JsonResult> GetAllPendRecList()
        {
            try
            {
                List<stallbookinglist> patientDTOs = new List<stallbookinglist>();
                HttpResponseMessage response = await clim.GetAllPendRecList(_configuration.GetValue<string>("MySettings:MasterUrl"), token);

                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                if (resmod.status)
                {
                    IEnumerable<stallbookinglist> obj = JsonConvert.DeserializeObject<IEnumerable<stallbookinglist>>(resmod.details.ToString());
                    patientDTOs = obj.ToList();
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                }

                return Json(new { data = patientDTOs });
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return null;
            }
        }

        [HttpGet]
        public async Task<stallbookingDTO> GetBookingDetail(string bookingid)
        {
            stallbookingDTO pat = new stallbookingDTO();

            CenCommonManager<stallbookingDTO> cm = new CenCommonManager<stallbookingDTO>();
            try
            {
                HttpResponseMessage response = await cm.GetById(bookingid.ToString(), _configuration.GetValue<string>("MySettings:MasterUrl") + "stallbooking/", token);
                string apiResponse = await response.Content.ReadAsStringAsync();
                ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                if (resmod.status)
                {
                    stallbookingDTO obj = JsonConvert.DeserializeObject<stallbookingDTO>(resmod.details.ToString());
                    pat = obj;
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
            }

            return pat;
        }

    }
}
