using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace Event.Controllers
{
    public class CenBaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (HttpContext.Session.GetString("token") != null)
                base.OnActionExecuting(filterContext);
            else
                filterContext.Result = new RedirectResult("~/CenLogin/Index");
            //    if (HttpContext.Session.GetString("opdportal") != "0")
            //    filterContext.Result = new RedirectResult("~/CenLogin/Index");
            //else if (HttpContext.Session.GetString("labportal") == "1")
            //    filterContext.Result = new RedirectResult("~/LabLogin/Index");
            //else
            //    filterContext.Result = new RedirectResult("~/OPDLogin/Index");
        }
        public string token
        {
            get
            {
                return HttpContext.Session.GetString("token");
            }
        }

        public string GetTokenValue(string key)
        {
            string val = "";
            try
            {
                string token = HttpContext.Session.GetString("token");
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(token);
                var tokenS = jsonToken as JwtSecurityToken;
                val = tokenS.Claims.First(claim => claim.Type.ToLower() == key.ToLower()).Value;
                return val;
            }
            catch (Exception ex)
            {
                throw;
            }
            return val;
        }

        public double GetTokenCenterIDValue(string key)
        {
            double val = 0;
            try
            {
                string token = HttpContext.Session.GetString("token");
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(token);
                var tokenS = jsonToken as JwtSecurityToken;
                if (tokenS.Claims.FirstOrDefault(claim => claim.Type == "centreid") != null)
                    val = double.Parse(tokenS.Claims.First(claim => claim.Type == "centreid").Value);
                return val;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
