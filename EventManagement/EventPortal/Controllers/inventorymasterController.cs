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
    public class inventorymasterController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<inventorymasterDTO> cm = new CenCommonManager<inventorymasterDTO>();

        public inventorymasterController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "inventorymaster/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enminventorymaster).ToList().FirstOrDefault();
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
                    return RedirectToAction("List", "inventorymaster");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "inventorymaster");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "inventorymaster");
                }

                inventorymasterDTO roleDTO = new inventorymasterDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        roleDTO = JsonConvert.DeserializeObject<inventorymasterDTO>(resmod.details.ToString());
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


                if (roleDTO != null)
                {
                    if (roleDTO.itemphoto1 != null)
                    {
                        var filepath = PortalUrl + "itemphoto1" + $@"\{roleDTO.itemphoto1}";
                        roleDTO.itemphoto1path = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl + $@"\{imgname}";
                        roleDTO.itemphoto1path = filepath.Replace(@"\\", @"\");
                    }

                    if (roleDTO.itemphoto2 != null)
                    {
                        var filepath = PortalUrl + "itemphoto2" + $@"\{roleDTO.itemphoto2}";
                        roleDTO.itemphoto2path = filepath.Replace(@"\\", @"\");
                    }
                    else
                    {
                        var imgname = "Images\\image.jpg";
                        var filepath = PortalUrl + $@"\{imgname}";
                        roleDTO.itemphoto2path = filepath.Replace(@"\\", @"\");
                    }


                }
                else
                {
                    var imgname = "Images\\image.jpg";
                    var filepath = PortalUrl + $@"\{imgname}";
                    roleDTO.itemphoto1path = filepath.Replace(@"\\", @"\");
                    roleDTO.itemphoto2path = filepath.Replace(@"\\", @"\");
                }


                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("recstatus", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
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
        public async Task<JsonResult> Index(inventorymasterDTO dTO)
        {
            GeneralEntity clsgen = new GeneralEntity();
            try
            {


                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(dTO.itemcode))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Code Required.");
                    }
                    else if (string.IsNullOrEmpty(dTO.itemcategory))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Category Required.");
                    }
                    else if (string.IsNullOrEmpty(dTO.itemname))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Name Required.");
                    }
                    else if (clsgen.Null2lng(dTO.itemlength)<=0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Length Required.");
                    }
                    else if (clsgen.Null2lng(dTO.itemwidth)<=0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Width Required.");
                    }
                    else if (clsgen.Null2lng(dTO.paddingsize)<=0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Padding Size Required.");
                    }
                    else if (clsgen.Null2Dbl(dTO.itemprice)<=0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Item Price Required.");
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

        [HttpPost]
        public async Task<JsonResult> SaveFileData(invimagedtos model)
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
                        var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "itemphoto1")).Root + $@"\{newFileName}";
                        using (FileStream fs = System.IO.File.Create(filepath))
                        {
                            files[0].CopyTo(fs);
                            fs.Flush();
                        }
                        model.itemphoto1 = newFileName;
                    }
                }
                else
                {
                    var files = Request.Form.Files;

                    var fileName = Path.GetFileName(files[0].FileName);
                    var myUniqueFileName = Convert.ToString(model.id);
                    var fileExtension = Path.GetExtension(fileName);
                    var newFileName = String.Concat(myUniqueFileName, fileExtension);
                    var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "itemphoto1")).Root + $@"\{newFileName}";
                    using (FileStream fs = System.IO.File.Create(filepath))
                    {
                        files[0].CopyTo(fs);
                        fs.Flush();
                    }
                    model.itemphoto1 = newFileName;

                    var fileName1 = Path.GetFileName(files[1].FileName);
                    var myUniqueFileName1 = Convert.ToString(model.id);
                    var fileExtension1 = Path.GetExtension(fileName1);
                    var newFileName1 = String.Concat(myUniqueFileName1, fileExtension1);
                    var filepath1 = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "itemphoto2")).Root + $@"\{newFileName1}";
                    using (FileStream fs = System.IO.File.Create(filepath1))
                    {
                        files[1].CopyTo(fs);
                        fs.Flush();
                    }
                    model.itemphoto2 = newFileName1;

                }

                string constr = _configuration.GetConnectionString("DefaultConnection");
                GeneralEntity objcls = new GeneralEntity();
                string sqlstr = "";

                sqlstr = " update inventorymaster set itemphoto1 = '" + model.itemphoto1 + "', itemphoto2 = '" + model.itemphoto2 + "' where id = '" + model.id + "' ";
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
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return RedirectToAction("Index", "Master");
            }
            else
            {
                if (rights.addrights == false && rights.editrights == false && rights.deleterights == false && rights.exportrights == false && rights.viewrights == false)
                {
                    return RedirectToAction("Index", "Master");
                }
            }

            List<inventorymasterlist> roleDTO = new List<inventorymasterlist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreId(ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<inventorymasterlist> obj = JsonConvert.DeserializeObject<IEnumerable<inventorymasterlist>>(resmod.details.ToString());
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
