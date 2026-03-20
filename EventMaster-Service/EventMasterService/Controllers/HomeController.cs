using EventMasterService.core.DTOS;
using EventMasterService.Models;
using EventMasterService.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace EventMasterService.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICommonService _common;
        public HomeController(ILogger<HomeController> logger, ICommonService common)
        {
            _logger = logger;
            _common = common;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public ActionResult GetMultipleComboValue(Guid centreid, string combokey)
        {
            ResponseModel ph = new ResponseModel();
            ResponseDetailModel phd = new ResponseDetailModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var result = _common.GetMultipleComboValue(centreid, combokey);
                    ph.status = true;
                    ph.msg = "Successfully";
                    ph.details = result;
                }
                else
                {
                    List<errormsg> errormsgs = new List<errormsg>();
                    var errors = new List<string>();
                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            errormsg error1 = new errormsg();
                            error1.errmsg = error.ErrorMessage;
                            errormsgs.Add(error1);
                        }
                    }
                    ph.status = false;
                    ph.msg = "Error";
                    ph.details = errormsgs;
                }
            }
            catch (Exception ex)
            {
                ph.status = false;
                ph.msg = ex.Message;
                ph.details = "";
            }
            var DATA = JsonConvert.SerializeObject(ph, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                        });
            return Content(DATA, "application/json");
        }
        
    }
}
