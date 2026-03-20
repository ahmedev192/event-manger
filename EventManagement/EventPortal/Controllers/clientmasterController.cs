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
    public class clientmasterController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;

        CenCommonManager<clientmasterDTO> cm = new CenCommonManager<clientmasterDTO>();

        public clientmasterController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "clientmaster/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmclientmaster).ToList().FirstOrDefault();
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
                    return RedirectToAction("List", "clientmaster");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "clientmaster");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "clientmaster");
                }

                clientmasterDTO userDTO = new clientmasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        userDTO = JsonConvert.DeserializeObject<clientmasterDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                if (userDTO != null)
                {
                    if (userDTO.clientlogo != null)
                    {
                        var filepath = PortalUrl + "clientlogo" + $@"\{userDTO.clientlogo}";
                        userDTO.clientlogopath = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl + $@"\{imgname}";
                        userDTO.clientlogopath = filepath.Replace(@"\\", @"\");
                    }
                }
                else
                {
                    var imgname = "Images\\image.jpg";
                    var filepath = PortalUrl + $@"\{imgname}";
                    userDTO.clientlogopath = filepath.Replace(@"\\", @"\");
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("citymaster,statemaster,countrymaster,yesnoonly,mstcategory,businesstype,", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.citymaster = commoncomboDTO.citymaster;
                    ViewBag.statemaster = commoncomboDTO.statemaster;
                    ViewBag.countrymaster = commoncomboDTO.countrymaster;
                    ViewBag.yesnoonly = commoncomboDTO.yesnoonly;
                    ViewBag.mstcategory = commoncomboDTO.mstcategory;
                    ViewBag.businesstype = commoncomboDTO.businesstype;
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
        public async Task<JsonResult> Index(clientmasterDTO dTO)
        {
            try
            {
                if (string.IsNullOrEmpty(dTO.clientname))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Client Name Required.");
                }
                else if (string.IsNullOrEmpty(dTO.contactperson))
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("Contact Person Name Required.");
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

        [HttpPost]
        public async Task<JsonResult> SaveFileData(clientimagedtos model)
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
                        var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "clientlogo")).Root + $@"\{newFileName}";
                        using (FileStream fs = System.IO.File.Create(filepath))
                        {
                            files[0].CopyTo(fs);
                            fs.Flush();
                        }
                        model.clientlogo = newFileName;
                    }
                }

                string constr = _configuration.GetConnectionString("DefaultConnection");
                GeneralEntity objcls = new GeneralEntity();
                string sqlstr = "";

                sqlstr = " update clientmaster set clientlogo = '" + model.clientlogo + "' where clientid = '" + model.id + "' ";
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
            //Check User Rights For Direct URL Call
            usergrouprightsDTO rights = await checkRights();
            if (rights == null)
                return RedirectToAction("Index", "Master");
            else
            {
                if (rights.addrights == false && rights.editrights == false && rights.deleterights == false && rights.exportrights == false && rights.viewrights == false)
                    return RedirectToAction("Index", "Master");
            }

            List<clientmasterlist> userDTO = new List<clientmasterlist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<clientmasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<clientmasterlist>>(resmod.details.ToString());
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
