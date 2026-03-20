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
    public class stallmasterController : CenBaseController
    {

        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<stallmasterDTO> cm = new CenCommonManager<stallmasterDTO>();

        public stallmasterController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "stallmaster/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmstallmaster).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index(string id, string eventid, string openfrom)
        {
            try
            {
                ////Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("List", "stallmaster");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "stallmaster");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "stallmaster");
                }

                stallmasterDTO roleDTO = new stallmasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        roleDTO = JsonConvert.DeserializeObject<stallmasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                roleDTO.openfrom = "";
                if (!string.IsNullOrEmpty(eventid)) { roleDTO.eventid = Guid.Parse(eventid); }
                if (!string.IsNullOrEmpty(openfrom)) { roleDTO.openfrom = openfrom; }

                if (roleDTO != null)
                {
                    if (roleDTO.stallimage != null)
                    {
                        var filepath = PortalUrl + "stallimage" + $@"\{roleDTO.stallimage}";
                        roleDTO.stallimagepath = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl + $@"\{imgname}";
                        roleDTO.stallimagepath = filepath.Replace(@"\\", @"\");
                    }
                }
                else
                {
                    var imgname = "Images\\image.jpg";
                    var filepath = PortalUrl + $@"\{imgname}";
                    roleDTO.stallimagepath = filepath.Replace(@"\\", @"\");
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("eventmaster,hallmaster,section,areamaster,manager,agency,stalllayout,", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.eventmaster = commoncomboDTO.eventmaster;
                    ViewBag.hallmaster = commoncomboDTO.hallmaster;
                    ViewBag.section = commoncomboDTO.section;
                    ViewBag.areamaster = commoncomboDTO.areamaster;
                    ViewBag.manager = commoncomboDTO.manager;
                    ViewBag.agency = commoncomboDTO.agency;
                    ViewBag.stalllayout = commoncomboDTO.stalllayout;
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
        public async Task<JsonResult> Index(stallmasterDTO dTO)
        {
            try
            {


                if (ModelState.IsValid)
                {
                    if (dTO.sectionid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Section Required.");
                    }
                    else if (dTO.eventid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Event Required.");
                    }
                    else if (dTO.hallid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Hall Required.");
                    }
                    else if (dTO.sectionid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Section Required.");
                    }
                    else if (String.IsNullOrEmpty( dTO.stallsize ))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Stall Size Required.");
                    }
                    else if (dTO.stallsize1 <= 0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Size Required.");
                    }
                    else if (dTO.stallsize2 <= 0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Size Required.");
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

        [HttpPost]
        public async Task<JsonResult> SaveFileData(stallimagedtos model)
        {
            var file = Request.Form.Files;

            if (Request.Form.Files.Count() > 0)
            {
                if (Request.Form.Files.Count() == 1)
                {
                    var files = Request.Form.Files;
                    var name = files[0].Name;
                    if (name == "files")
                    {
                        var fileName = Path.GetFileName(files[0].FileName);
                        var myUniqueFileName = Convert.ToString(model.id);
                        var fileExtension = Path.GetExtension(fileName);
                        var newFileName = String.Concat(myUniqueFileName, fileExtension);
                        var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "stallimage")).Root + $@"\{newFileName}";
                        using (FileStream fs = System.IO.File.Create(filepath))
                        {
                            files[0].CopyTo(fs);
                            fs.Flush();
                        }
                        model.stallimage = newFileName;
                    }
                }
               
                string constr = _configuration.GetConnectionString("DefaultConnection");
                GeneralEntity objcls = new GeneralEntity();
                string sqlstr = "";

                sqlstr = " update stallmaster set stallimage = '" + model.stallimage + "' where stallid = '" + model.id + "' ";
                objcls.ExecuteMsSqlCommand(sqlstr, constr);

                Response.StatusCode = (int)HttpStatusCode.OK;
                return Json(Event.Core.Resources.EventPortal.success_message);

            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return Json(Event.Core.Resources.EventPortal.success_message);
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

            List<stallmasterlist> roleDTO = new List<stallmasterlist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<stallmasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<stallmasterlist>>(resmod.details.ToString());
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
