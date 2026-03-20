using Event.Controllers;
using Event.Core.Entities.DTO;
using Event.Core.Entities.Enums;
using Event.Infrastructure.Helpers;
using EventPortal.Manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace EventPortal.Controllers
{
    public class receiptentryController : CenBaseController
    {

        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        CenCommonManager<receiptentryDTO> cm = new CenCommonManager<receiptentryDTO>();

        public receiptentryController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            ServiceApiURL = ServiceURL + "receiptentry/";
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
                    rights = rolerightsDTO.ToList().Where(c => c.rightsid == (int)enmforms.enmpaymententry).ToList().FirstOrDefault();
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
                    return RedirectToAction("List", "receiptentry");
                else
                {
                    if (id != null && rights.editrights == false)
                        return RedirectToAction("List", "receiptentry");
                    else if (String.IsNullOrEmpty(id) && rights.addrights == false)
                        return RedirectToAction("List", "receiptentry");
                }

                receiptentryDTO roleDTO = new receiptentryDTO();
                if (id != null)
                {
                    HttpResponseMessage response = (HttpResponseMessage)await cm.GetById(id, ServiceApiURL, token);
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
                    if (resmod.status)
                    {
                        Response.StatusCode = (int)HttpStatusCode.OK;
                        roleDTO = JsonConvert.DeserializeObject<receiptentryDTO>(resmod.details.ToString());
                    }
                    else
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
                    }
                }

                //To Fill Centre Combo
                HttpResponseMessage combo_response = (HttpResponseMessage)await cm.GetMultipleCombo("eventmaster,clientmaster,stallmaster,paymentmode,", ServiceURL, token);
                string comboapiResponse = await combo_response.Content.ReadAsStringAsync();
                ResponseModel resmodcombo = JsonConvert.DeserializeObject<ResponseModel>(comboapiResponse);
                if (resmodcombo.status)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    DdlPropertyModel commoncomboDTO = JsonConvert.DeserializeObject<DdlPropertyModel>(resmodcombo.details.ToString());
                    ViewBag.eventmaster = commoncomboDTO.eventmaster;
                    ViewBag.clientmaster = commoncomboDTO.clientmaster;
                    ViewBag.stallmaster = commoncomboDTO.stallmaster;
                    ViewBag.paymentmode = commoncomboDTO.paymentmode;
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
        public async Task<JsonResult> Index(receiptentryDTO dTO)
        {
            try
            {


                if (ModelState.IsValid)
                {
                    if (dTO.eventid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Event Required.");
                    }
                    else if (dTO.clientid == Guid.Empty)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Client Name Required.");
                    }
                    else if (String.IsNullOrEmpty(dTO.paymentmode))
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Payment Mode Required.");
                    }
                    else if (dTO.receiptamt <= 0)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Receipt Amount Required.");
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
        public async Task<JsonResult> SaveFileData(receiptimagedtos model)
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
                        var filepath = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "receiptimage")).Root + $@"\{newFileName}";
                        using (FileStream fs = System.IO.File.Create(filepath))
                        {
                            files[0].CopyTo(fs);
                            fs.Flush();
                        }
                        model.receiptimage = newFileName;
                    }
                }

                string constr = _configuration.GetConnectionString("DefaultConnection");
                GeneralEntity objcls = new GeneralEntity();
                string sqlstr = "";

                sqlstr = " update receiptentry set receiptimage = '" + model.receiptimage + "' where receiptid = '" + model.id + "' ";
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

            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetRecordList(DateTime FromDate, DateTime ToDate)
        {
            var endDate = Convert.ToDateTime(ToDate);

            List<receiptentrylist> roleDTO = new List<receiptentrylist>();
            HttpResponseMessage response = (HttpResponseMessage)await cm.ListAllByCentreDatewise(FromDate, endDate, ServiceApiURL, token);
            string apiResponse = await response.Content.ReadAsStringAsync();
            ResponseModel resmod = JsonConvert.DeserializeObject<ResponseModel>(apiResponse);
            if (resmod.status)
            {
                IEnumerable<receiptentrylist> obj = JsonConvert.DeserializeObject<IEnumerable<receiptentrylist>>(resmod.details.ToString());
                roleDTO = obj.ToList();
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(cm.getErrors(response.Content.ReadAsStringAsync().Result));
            }

            return Json(new { data = roleDTO });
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

        public async Task<IActionResult> RepPrint(string id)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity objcls = new GeneralEntity();
            string builder = "";

            try
            {

                string reportname = "";
                reportname = "receipt.html";
                var filepath1 = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "reporttemplate")).Root + $@"\{reportname}";

                builder = System.IO.File.ReadAllText(filepath1);

                if (builder != "")
                {
                    builder = generatereporttemplate(id);
                }
                else
                {
                    return Json("Report Template Not Found");
                }


                return Content(builder, "text/html; charset=utf-8");
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json(ex.Message);
            }
        }

        private string generatereporttemplate(string id)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity objcls = new GeneralEntity();
            string builder = "", sqlstr = "";
            DataTable dt;

            string TopMargin = "0mm", BottomMargin = "0mm", LeftMargin = "0mm", RightMargin = "0mm", headertype = "0mm", headerimgpath = "", footerimagepath = "", headerwith = "";

            string retbuilder = "";
            try
            {

                headerimgpath = "";
                string PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
                sqlstr = "";
                sqlstr = "select headerimage,footerimage from userinfo  ";
                dt = objcls.FillDataTable(sqlstr, "rec", constr);
                if (dt.Rows.Count > 0)
                {

                    if (objcls.Null2Str(dt.Rows[0]["headerimage"]) != "")
                    {
                        var filepath = PortalUrl + "headerimage" + $@"\{objcls.Null2Str(dt.Rows[0]["headerimage"])}";
                        headerimgpath = filepath;
                    }
                    if (objcls.Null2Str(dt.Rows[0]["footerimage"]) != "")
                    {
                        var filepath = PortalUrl + "footerimage" + $@"\{objcls.Null2Str(dt.Rows[0]["footerimage"])}";
                        footerimagepath = filepath;
                    }
                }

                LeftMargin = "5mm";
                RightMargin = "5mm";
                TopMargin = "5mm";
                BottomMargin = "5mm";

                headerwith = "Header Image";

                string reportname = "";
                reportname = "receipt.html";
                var filepath1 = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "reporttemplate")).Root + $@"\{reportname}";

                builder = System.IO.File.ReadAllText(filepath1);

                if (builder != "")
                {
                    builder = builder.Replace("#topmargin#", TopMargin);
                    builder = builder.Replace("#leftmargin#", LeftMargin);
                    builder = builder.Replace("#rightmargin#", RightMargin);
                    builder = builder.Replace("#bottommargin#", BottomMargin);

                    string img = "";

                    if (headerwith == "Header Image")
                    {
                        if (headerimgpath != "") { img = "<input type='image'  width='120' height='120' src='" + headerimgpath + "' />"; } else { img = ""; }
                        builder = builder.Replace("#LeftHeader#", img);
                    }
                    else if (headerwith == "Left Image")
                    {
                        if (headerimgpath != "") { img = "<input type='image'  width='120' height='120' src='" + headerimgpath + "' />"; } else { img = ""; }
                        builder = builder.Replace("#LeftHeader#", img);
                    }
                    else
                    {
                        img = "";
                        builder = builder.Replace("#LeftHeader#", img);
                    }

                    if (footerimagepath != "")
                    {
                        img = "<input type='image'  width='900' height='80' src='" + footerimagepath + "' />";
                        builder = builder.Replace("#FooterHeader#", img);
                    }
                    else
                    {
                        img = "";
                        builder = builder.Replace("#FooterHeader#", img);
                    }

                    sqlstr = "";
                    sqlstr = "select * from receiptentrylist where receiptid='" + id + "' ";
                    DataTable dtrec = objcls.FillDataTable(sqlstr, "rec", constr);
                    if (dtrec.Rows.Count > 0)
                    {

                        builder = builder.Replace("#reporttitle#", "Receipt");

                        builder = builder.Replace("#recno#", objcls.Null2Str(dtrec.Rows[0]["receiptcode"]));
                        builder = builder.Replace("#recdate#", Convert.ToDateTime(dtrec.Rows[0]["receiptdate"]).ToString("dd/MM/yyyy"));

                        builder = builder.Replace("#custname#", objcls.Null2Str(dtrec.Rows[0]["clientname"]));

                        builder = builder.Replace("#amtword#", "Rs. " + ChangeNumberInWorld.ConvertToWords(objcls.Null2Str(dtrec.Rows[0]["receiptamt"])));

                        builder = builder.Replace("#paymenttype#", objcls.Null2Str(dtrec.Rows[0]["paymentmode"]));

                        string paymentfor = "";
                        paymentfor = " Event Name : " + objcls.Null2Str(dtrec.Rows[0]["eventname"]) + " / Section Name : " + objcls.Null2Str(dtrec.Rows[0]["sectionname"]) + " / Stall No : " + objcls.Null2Str(dtrec.Rows[0]["stallno"]);

                        builder = builder.Replace("#paymentfor#", objcls.Null2Str(paymentfor));

                        builder = builder.Replace("#recamt#", Convert.ToDouble(dtrec.Rows[0]["receiptamt"]).ToString("0.00"));

                        sqlstr = "";
                        sqlstr = " select paymentmode, transacitonno, transactiondate, bankname, remarks from receiptentry where receiptid= '" + id + "' ";
                        DataTable dt1= objcls.FillDataTable(sqlstr, "rec", constr);
                        if(dt1.Rows.Count>0)
                        {

                            string paystr = "";

                            if (objcls.Null2Str(dt1.Rows[0]["paymentmode"])!="Cash Payment")
                            {
                                paystr= " By Transaction No : " + objcls.Null2Str(dt1.Rows[0]["transacitonno"]) + " / Bank Name : " + objcls.Null2Str(dt1.Rows[0]["bankname"]) + " / Transaction Date : " + Convert.ToDateTime(dt1.Rows[0]["transactiondate"]).ToString("dd/MM/yyyy");
                            }

                            builder = builder.Replace("#transdetails#", objcls.Null2Str(paystr));
                            builder = builder.Replace("#paymentremarks#", objcls.Null2Str(dt1.Rows[0]["remarks"]));
                        }


                    }

                }

                retbuilder = builder;

            }
            catch (Exception ex)
            {

                throw;
            }

            return retbuilder;
        }

    }
}
