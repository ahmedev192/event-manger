using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using EventMasterService.core.Entities;
using EventMasterService.Service.Interface;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Newtonsoft.Json;
using EventMasterService.core.DTOS;
using System.Threading.Tasks;
using EventMasterService.Core.DTOS;
using System.Linq;

namespace EventMasterService.Controllers
{
    public class UserInfoController : Controller
    {
        private readonly IUserInfoService _User;

        public UserInfoController(IUserInfoService UserInfo)
        {
            _User = UserInfo;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetById(long Id)
        {
            ResponseModel ph = new ResponseModel();
            try
            {

                var result = _User.GetById(Id);
                ph.status = true;
                ph.msg = "Successfully";
                ph.details = result;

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

        [HttpGet]
        public ActionResult GetAllList()
        {
            ResponseModel ph = new ResponseModel();
            string msg = "";
            try
            {
                var result = _User.GetAllList();
                ph.status = true;
                ph.msg = "Successfully";
                ph.details = result;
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

        [HttpPost]
        public async Task<ActionResult> SaveData([FromBody] userinfoDTO entity)
        {
            ResponseModel ph = new ResponseModel();
            try
            {
                var re = Request;
                var headers = re.Headers;
                if (headers.ContainsKey("access-token"))
                {
                    string token = headers.Where(c => c.Key == "access-token").Select(c => c.Value).FirstOrDefault();
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(token);
                    var tokenS = jsonToken as JwtSecurityToken;

                    if (ModelState.IsValid)
                    {
                        int result = _User.SaveData(entity);
                        if (result != 1)
                        {
                            if (result == 2)
                            {
                                ph.status = false;
                                ph.msg = "Error";
                                ph.details = "Already Exist.!";
                            }
                            else
                            {
                                ph.status = false;
                                ph.msg = "Error";
                                ph.details = "Error";
                            }
                        }
                        else
                        {
                            ph.status = true;
                            ph.msg = "Successfully";
                            ph.details = "";

                        }
                    }
                    else
                    {
                        var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new { x.Key, x.Value.Errors })
                        .ToArray();
                        string err = "";
                        for (var i = 0; i < errors[0].Errors.Count(); i++)
                        {
                            err += errors[0].Errors[i].ErrorMessage.ToString();
                        }

                        ph.status = false;
                        ph.msg = "Error";
                        ph.details = err;
                    }
                }
                else
                {
                    ph.status = false;
                    ph.msg = "Invalid Token";
                    ph.details = "";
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
