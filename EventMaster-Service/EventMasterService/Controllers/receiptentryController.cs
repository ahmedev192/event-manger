using AutoMapper.Configuration;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Infrastructure;
using EventMasterService.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace EventMasterService.Controllers
{
    public class receiptentryController : Controller
    {
        private readonly IreceiptentryService _receiptentry;
        
        public receiptentryController(IreceiptentryService receiptentry)
        {
            _receiptentry = receiptentry;
        }

        [HttpGet]
        public ActionResult GetById(Guid Id)
        {
            ResponseModel ph = new ResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    string msg = "The id field must not be empty";
                    ph.status = false;
                    ph.msg = msg;
                    ph.details = "";
                }
                else
                {
                    var result = _receiptentry.GetById(Id);
                    ph.status = true;
                    ph.msg = "Successfully";
                    ph.details = result;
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

        [HttpGet]
        public ActionResult GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            ResponseModel ph = new ResponseModel();
            string msg = "";
            try
            {
                var result = _receiptentry.GetAllListdatewise(fromdate, todate);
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
        public async Task<ActionResult> SaveData([FromBody] receiptentryDTO entity)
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
                    entity.addedby = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "loginid").Value);
                    entity.updatedby = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "loginid").Value);

                    if (ModelState.IsValid)
                    {
                        int result = _receiptentry.SaveData(entity);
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

        [HttpPost]
        public ActionResult Delete([FromBody] DeleteDTO delentity)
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
                    delentity.delby = Convert.ToString(tokenS.Claims.First(claim => claim.Type == "loginid").Value);

                    if (delentity.id == Guid.Empty)
                    {
                        string msg = "The id,delby field must not be empty";
                        ph.status = false;
                        ph.msg = msg;
                        ph.details = "";
                    }
                    else
                    {
                        var result = _receiptentry.Delete(delentity);
                        if (result != 1)
                        {
                            ph.status = false;
                            ph.msg = "Error";
                            ph.details = "Error";
                        }
                        else
                        {
                            ph.status = true;
                            ph.msg = "Successfully";
                            ph.details = "";

                        }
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

        [HttpGet]
        public ActionResult GetAllPendRecList()
        {
            ResponseModel ph = new ResponseModel();
            string msg = "";
            try
            {
                var result = _receiptentry.GetAllPendRecList();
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


    }
}
