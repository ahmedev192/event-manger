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
    public class CenHospController : CenBaseController
    {
        private readonly string PortalUrl;
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;

        CenCommonManager<userinfoDTO> cm = new CenCommonManager<userinfoDTO>();

        public CenHospController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "UserInfo/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmcompmaster).ToList().FirstOrDefault();
                }
            }
            return rights;
        }

        public async Task<IActionResult> Index(string id)
        {
            try
            {

                var centreid = Convert.ToInt64(GetTokenValue("infoid"));

                ////Check User Rights For Direct URL Call
                usergrouprightsDTO rights = await checkRights();
                if (rights == null)
                    return RedirectToAction("Index", "Master");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("Index", "Master");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("Index", "Master");
                }

                userinfoDTO userDTO = new userinfoDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        userDTO = JsonConvert.DeserializeObject<userinfoDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                if (userDTO != null)
                {
                    if (userDTO.headerimage != null)
                    {
                        var filepath = PortalUrl + "headerimage" + $@"\{userDTO.headerimage}";
                        userDTO.headerimagepath = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl  + $@"\{imgname}";
                        userDTO.headerimagepath = filepath.Replace(@"\\", @"\");
                    }
            
                    if (userDTO.footerimage != null)
                    {
                        var filepath = PortalUrl + "footerimage" + $@"\{userDTO.footerimage}";
                        userDTO.footerimagepath = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl +  $@"\{imgname}";
                        userDTO.footerimagepath = filepath.Replace(@"\\", @"\");
                    }
                    

                }
                else
                {
                    var imgname = "Images\\image.jpg";
                    var filepath = PortalUrl + $@"\{imgname}";
                    userDTO.headerimagepath = filepath.Replace(@"\\", @"\");
                    userDTO.footerimagepath = filepath.Replace(@"\\", @"\");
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
        public async Task<JsonResult> Index(userinfoDTO dTO)
        {
            try
            {

                if (ModelState.IsValid)
                {

                    if (string.IsNullOrEmpty(dTO.compname))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Hospital Name Required.");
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
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveFileData(userinfophotodtos model)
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
                        var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "headerimage")).Root + $@"\{newFileName}";
                        using (FileStream fs = System.IO.File.Create(filepath))
                        {
                            files[0].CopyTo(fs);
                            fs.Flush();
                        }
                        model.headerimage = newFileName;
                    }
                }
                else
                {
                    var files = Request.Form.Files;

                    var fileName = Path.GetFileName(files[0].FileName);
                    var myUniqueFileName = Convert.ToString(model.id);
                    var fileExtension = Path.GetExtension(fileName);
                    var newFileName = String.Concat(myUniqueFileName, fileExtension);
                    var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "headerimage")).Root + $@"\{newFileName}";
                    using (FileStream fs = System.IO.File.Create(filepath))
                    {
                        files[0].CopyTo(fs);
                        fs.Flush();
                    }
                    model.headerimage = newFileName;
                    
                    var fileName1 = Path.GetFileName(files[1].FileName);
                    var myUniqueFileName1 = Convert.ToString(model.id);
                    var fileExtension1 = Path.GetExtension(fileName1);
                    var newFileName1 = String.Concat(myUniqueFileName1, fileExtension1);
                    var filepath1 = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "footerimage")).Root + $@"\{newFileName1}";
                    using (FileStream fs = System.IO.File.Create(filepath1))
                    {
                        files[1].CopyTo(fs);
                        fs.Flush();
                    }
                    model.footerimage = newFileName1;
                    
                }

                string constr = _configuration.GetConnectionString("DefaultConnection");
                GeneralEntity objcls = new GeneralEntity();
                string sqlstr = "";

                sqlstr = " update userinfo set headerimage = '" + model.headerimage + "', footerimage = '" + model.footerimage + "' where infoid = '" + model.id + "' ";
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

            List<userinfoDTO> userDTO = new List<userinfoDTO>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<userinfoDTO> obj = JsonConvert.DeserializeObject<IEnumerable<userinfoDTO>>(resmod.details.ToString());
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
