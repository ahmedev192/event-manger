using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using Event.Controllers;
using EventPortal.Manager;
using System.Data;
using Event.Core.Entities.DTO;

namespace EventPortal.Controllers
{
    public class MasterController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        private readonly Random random = new Random();
        private readonly string Name;

        public MasterController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            ServiceURL = _configuration.GetValue<string>("MySettings:OPDUrl");
            ServiceApiURL = "Home";
        }

        public IActionResult Index()
        {
            dashboarddto model = new dashboarddto();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                model.eventcnt = 0;
                model.clientcnt = 0;
                model.recamt = 0;
                model.pendamt = 0;

                sqlstr = "";
                sqlstr = " select count(*) as total from eventmaster where isnull(delflg,0) = 0 ";
                dt = clsgen.FillDataTable(sqlstr, "ev", constr);
                if (dt.Rows.Count > 0) { model.eventcnt = clsgen.Null2lng(dt.Rows[0]["total"]); }
                
                sqlstr = "";
                sqlstr = " select count(*) as total from clientmaster where isnull(delflg,0) = 0 ";
                dt = clsgen.FillDataTable(sqlstr, "ev", constr);
                if (dt.Rows.Count > 0) { model.clientcnt = clsgen.Null2lng(dt.Rows[0]["total"]); }
                
                sqlstr = "";
                sqlstr = " select isnull(sum(receiptamt),0) as receiptamt from receiptentry  where isnull(delflg,0) = 0 ";
                dt = clsgen.FillDataTable(sqlstr, "ev", constr);
                if (dt.Rows.Count > 0) { model.recamt = clsgen.Null2Dbl(dt.Rows[0]["receiptamt"]); }
                
                sqlstr = "";
                sqlstr = " select isnull(sum(pendamt),0) as pendamt from stallbookinglist ";
                dt = clsgen.FillDataTable(sqlstr, "ev", constr);
                if (dt.Rows.Count > 0) { model.pendamt = clsgen.Null2Dbl(dt.Rows[0]["pendamt"]); }
                
                return View(model);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
