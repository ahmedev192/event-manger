using AutoMapper;
using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EventMasterService.Application.Interfaces;
using System.Net;
using EventMasterService.Infrastructure.Entity;
using EventMasterService.Infrastructure.Helpers;
using EventMasterService.Core.DTOS;
using System.Data;

namespace EventMasterService.Infrastructure.Repositories
{
    public class CommonRepository : ICommonRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        /// <summary>
        /// Constructor
        /// </summary>
        public CommonRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public DdlPropertyModel GetMultipleComboValue(Guid centreid, string mstname)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                List<string> TagIds = mstname.Split(',').ToList();

                #region "Master var declaration List"
                
                List<DdlValueModel> Lst_sectiontype = new List<DdlValueModel>();
                List<DdlValueModel> Lst_paymentmode = new List<DdlValueModel>();
                List<DdlValueModel> Lst_stalllayout = new List<DdlValueModel>();
                List<DdlValueModel> Lst_yesnoonly = new List<DdlValueModel>();
                List<DdlValueModel> Lst_recstatus = new List<DdlValueModel>();
                List<DdlValueModel> Lst_country = new List<DdlValueModel>();
                List<DdlValueModel> Lst_state = new List<DdlValueModel>();
                List<DdlValueModel> Lst_city = new List<DdlValueModel>();
                List<DdlValueModel> Lst_eventtype = new List<DdlValueModel>();
                List<DdlValueModel> Lst_eventcategory = new List<DdlValueModel>();
                List<DdlValueModel> Lst_mstcategory = new List<DdlValueModel>();
                List<DdlValueModel> Lst_usermaster = new List<DdlValueModel>();
                List<DdlValueModel> Lst_usergroupmaster = new List<DdlValueModel>();
                List<DdlValueModel> Lst_hallmaster= new List<DdlValueModel>();
                List<DdlValueModel> Lst_invitem= new List<DdlValueModel>();
                List<DdlValueModel> Lst_section = new List<DdlValueModel>();
                List<DdlValueModel> Lst_event = new List<DdlValueModel>();
                List<DdlValueModel> Lst_area = new List<DdlValueModel>();
                List<DdlValueModel> Lst_manager = new List<DdlValueModel>();
                List<DdlValueModel> Lst_agency= new List<DdlValueModel>();
                List<DdlValueModel> Lst_clientmaster = new List<DdlValueModel>();
                List<DdlValueModel> Lst_stallmaster = new List<DdlValueModel>();
                List<DdlValueModel> Lst_businesstype = new List<DdlValueModel>();
                List<DdlValueModel> Lst_businesscategory = new List<DdlValueModel>();
                List<DdlValueModel> Lst_servicetype = new List<DdlValueModel>();

                #endregion

                string sqlstr = "";
                DataTable dt;
                GeneralEntity clsgen = new GeneralEntity();

                foreach (string field in TagIds)
                {
                    if (field == "hallmaster")
                    {
                        sqlstr = "";
                        sqlstr = " select id,hallno from hallmaster where isnull(delflg,0) = 0 order by hallno ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["hallno"]);
                                referencevalueModel.field = "hallmaster";
                                Lst_hallmaster.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "invitem")
                    {
                        sqlstr = "";
                        sqlstr = " select id,itemname from inventorymaster where isnull(delflg,0) = 0 order by itemname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["itemname"]);
                                referencevalueModel.field = "inventorymaster";
                                Lst_invitem.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "usergroupmaster")
                    {
                        sqlstr = "";
                        sqlstr = " select groupid, groupname from usergroupmaster where isnull(delflg, 0) = 0 order by groupname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["groupid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["groupname"]);
                                referencevalueModel.field = "usergroupmaster";
                                Lst_usergroupmaster.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "usermaster")
                    {
                        sqlstr = "";
                        sqlstr = " select userid, username from usermaster where isnull(delflg, 0) = 0 and userstatus='Active' order by username ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["userid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["username"]);
                                referencevalueModel.field = "usermaster";
                                Lst_usermaster.Add(referencevalueModel);
                            }
                        }

                    }
                    if (field == "recstatus")
                    {
                        var lst_prefix = _Context.lookupmaster.Where(c => c.fieldname == "recstatus").OrderBy(c => c.fieldvalue);
                        foreach (var a in lst_prefix)
                        {
                            DdlValueModel referencevalueModel = new DdlValueModel();
                            referencevalueModel.id = Convert.ToString(a.id);
                            referencevalueModel.name = a.fieldvalue;
                            referencevalueModel.field = "recstatus";
                            Lst_recstatus.Add(referencevalueModel);
                        }
                    }
                    if (field == "paymentmode")
                    {
                        var lst_prefix = _Context.lookupmaster.Where(c => c.fieldname == "paymentmode").OrderBy(c => c.fieldvalue);
                        foreach (var a in lst_prefix)
                        {
                            DdlValueModel referencevalueModel = new DdlValueModel();
                            referencevalueModel.id = Convert.ToString(a.id);
                            referencevalueModel.name = a.fieldvalue;
                            referencevalueModel.field = "paymentmode";
                            Lst_paymentmode.Add(referencevalueModel);
                        }
                    }
                    if (field == "sectiontype")
                    {
                        var lst_prefix = _Context.lookupmaster.Where(c => c.fieldname == "sectiontype").OrderBy(c => c.fieldvalue);
                        foreach (var a in lst_prefix)
                        {
                            DdlValueModel referencevalueModel = new DdlValueModel();
                            referencevalueModel.id = Convert.ToString(a.id);
                            referencevalueModel.name = a.fieldvalue;
                            referencevalueModel.field = "sectiontype";
                            Lst_sectiontype.Add(referencevalueModel);
                        }
                    }
                    if (field == "stalllayout")
                    {
                        var lst_prefix = _Context.lookupmaster.Where(c => c.fieldname == "stalllayout").OrderBy(c => c.fieldvalue);
                        foreach (var a in lst_prefix)
                        {
                            DdlValueModel referencevalueModel = new DdlValueModel();
                            referencevalueModel.id = Convert.ToString(a.id);
                            referencevalueModel.name = a.fieldvalue;
                            referencevalueModel.field = "stalllayout";
                            Lst_stalllayout.Add(referencevalueModel);
                        }
                    }
                    if (field == "yesnoonly")
                    {
                        var lst_prefix = _Context.lookupmaster.Where(c => c.fieldname == "yesnoonly").OrderBy(c => c.fieldvalue);
                        foreach (var a in lst_prefix)
                        {
                            DdlValueModel referencevalueModel = new DdlValueModel();
                            referencevalueModel.id = Convert.ToString(a.id);
                            referencevalueModel.name = a.fieldvalue;
                            referencevalueModel.field = "yesnoonly";
                            Lst_yesnoonly.Add(referencevalueModel);
                        }
                    }
                    if (field == "countrymaster")
                    {

                        sqlstr = "";
                        sqlstr = " select countryid, countryname from countrymaster where isnull(delflg, 0) = 0 and isnull(recstatus,'') = 'Active' order by countryname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["countryid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["countryname"]);
                                referencevalueModel.field = "countrymaster";
                                Lst_country.Add(referencevalueModel);
                            }
                        }

                    }
                    if (field == "statemaster")
                    {
                        sqlstr = "";
                        sqlstr = " select stateid, statename from statemaster where isnull(delflg, 0) = 0 and isnull(recstatus,'') = 'Active' order by statename ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["stateid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["statename"]);
                                referencevalueModel.field = "statemaster";
                                Lst_state.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "citymaster")
                    {
                        sqlstr = "";
                        sqlstr = " select cityid, cityname from citymaster where isnull(delflg, 0) = 0 and isnull(recstatus,'') = 'Active' order by cityname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["cityid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["cityname"]);
                                referencevalueModel.field = "citymaster";
                                Lst_city.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "eventtype")
                    {
                        sqlstr = "";
                        sqlstr = " select id, typename from eventtypelist  order by typename ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["typename"]);
                                referencevalueModel.field = "eventtype";
                                Lst_eventtype.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "eventcategory")
                    {
                        sqlstr = "";
                        sqlstr = " select id, categoryname from eventcategorylist  order by categoryname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["categoryname"]);
                                referencevalueModel.field = "eventcategory";
                                Lst_eventcategory.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "mstcategory")
                    {
                        sqlstr = "";
                        sqlstr = " select id, categoryname from mstcategorylist  order by categoryname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["categoryname"]);
                                referencevalueModel.field = "mstcategory";
                                Lst_mstcategory.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "section")
                    {
                        sqlstr = "";
                        sqlstr = " select id, sectionname from sectionmaster where isnull(delflg,0) = 0 order by sectionname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["sectionname"]);
                                referencevalueModel.field = "sectionname";
                                Lst_section.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "eventmaster")
                    {
                        sqlstr = "";
                        sqlstr = " select eventid,eventname from eventmaster where isnull(delflg,0) = 0 order by eventname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["eventid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["eventname"]);
                                referencevalueModel.field = "eventmaster";
                                Lst_event.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "areamaster")
                    {
                        sqlstr = "";
                        sqlstr = " select id,area from stallarea where isnull(delflg,0) = 0 order by area ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["area"]);
                                referencevalueModel.field = "stallarea";
                                Lst_area.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "manager")
                    {
                        sqlstr = "";
                        sqlstr = " select id,personname from zonemanagermaster where isnull(delflg,0) = 0 order by personname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["personname"]);
                                referencevalueModel.field = "zonemanagermaster";
                                Lst_manager.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "agency")
                    {
                        sqlstr = "";
                        sqlstr = " select id,agencyname from agencymaster where isnull(delflg,0) = 0 order by agencyname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["agencyname"]);
                                referencevalueModel.field = "agencymaster";
                                Lst_agency.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "clientmaster")
                    {
                        sqlstr = "";
                        sqlstr = " select clientid,clientname from clientmaster where isnull(delflg,0) = 0 order by clientname ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["clientid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["clientname"]);
                                referencevalueModel.field = "clientmaster";
                                Lst_clientmaster.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "stallmaster")
                    {
                        sqlstr = "";
                        sqlstr = " select stallid,stallno from stallmaster where isnull(delflg,0) = 0 order by stallno ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["stallid"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["stallno"]);
                                referencevalueModel.field = "stallmaster";
                                Lst_stallmaster.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "businesstype")
                    {
                        sqlstr = "";
                        sqlstr = " select id,businesstype from mstbusinesstypelist ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["businesstype"]);
                                referencevalueModel.field = "businesstype";
                                Lst_businesstype.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "businesscategory")
                    {
                        sqlstr = "";
                        sqlstr = " select id,businesscategory from mstbusinesscategorylist ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["businesscategory"]);
                                referencevalueModel.field = "businesscategory";
                                Lst_businesscategory.Add(referencevalueModel);
                            }
                        }
                    }
                    if (field == "servicetype")
                    {
                        sqlstr = "";
                        sqlstr = " select id,servicetype from mstservicetypelist ";
                        dt = clsgen.FillDataTable(sqlstr, "tbl", constr);
                        if (dt.Rows.Count > 0)
                        {
                            for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                            {
                                DdlValueModel referencevalueModel = new DdlValueModel();
                                referencevalueModel.id = Convert.ToString(dt.Rows[cnt]["id"]);
                                referencevalueModel.name = Convert.ToString(dt.Rows[cnt]["servicetype"]);
                                referencevalueModel.field = "servicetype";
                                Lst_servicetype.Add(referencevalueModel);
                            }
                        }
                    }
                }

                DdlPropertyModel results = new DdlPropertyModel();

                #region "Master if condition for count"

                results.eventmaster = Lst_event;
                results.areamaster = Lst_area;
                results.manager = Lst_manager;
                results.agency = Lst_agency;
                results.clientmaster = Lst_clientmaster;
                results.stallmaster = Lst_stallmaster;

                results.hallmaster = Lst_hallmaster;
                results.invitem = Lst_invitem;
                results.section = Lst_section;
                results.usergroupmaster = Lst_usergroupmaster;
                results.usermaster = Lst_usermaster;
                results.recstatus = Lst_recstatus;
                results.yesnoonly = Lst_yesnoonly;
                results.stalllayout = Lst_stalllayout;
                results.paymentmode = Lst_paymentmode;
                results.sectiontype = Lst_sectiontype;
                results.countrymaster = Lst_country;
                results.statemaster = Lst_state;
                results.citymaster = Lst_city;
                results.eventtype = Lst_eventtype;
                results.eventcategory = Lst_eventcategory;
                results.mstcategory = Lst_mstcategory;
                results.businesstype = Lst_businesstype;
                results.businesscategory = Lst_businesscategory;
                results.servicetype = Lst_servicetype;

                #endregion

                return results;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
