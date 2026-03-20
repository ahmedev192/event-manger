using EventMasterService.Application.Interfaces;
using EventMasterService.core.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using EventMasterService.Infrastructure.Entity;
using EventMasterService.Infrastructure.Helpers;
using System.Linq;
using EventMasterService.core.DTOS;
using AutoMapper;
using EventMasterService.Core.DTOS;
using EventMasterService.Core.Entities;

namespace EventMasterService.Infrastructure.Repositories
{
    public class eventmasterRepository : IeventmasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public eventmasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public int Delete(DeleteDTO delentity)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            int output = 0;
            try
            {
                GeneralEntity clsgen = new GeneralEntity();
                clsgen.DeleteData("eventmaster", "eventid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

                output = 1;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                return -1;
                throw;
            }
            return output;
        }

        public eventmasterDTO GetById(Guid Id)
        {
            eventmasterDTO model = new eventmasterDTO();
            string sqlstr = "";
            DataTable dt;
            GeneralEntity clsgen = new GeneralEntity();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                var tpa = _Context.eventmaster.Where(c => c.eventid == Id).FirstOrDefault();
                var tpadto = _mapper.Map<eventmasterDTO>(tpa);

                List<eventhalldtlDTO> halldtl = new List<eventhalldtlDTO>();

                sqlstr = "";
                sqlstr = " select dtlid, hallid, hallno,zonearea,zonename,zonemanagerid,zonemanagermaster.personname " +
                                    " from eventhalldtl inner join hallmaster on (eventhalldtl.hallid=hallmaster.id) " +
                                    " left join zonemanagermaster on (eventhalldtl.zonemanagerid=zonemanagermaster.id) " +
                                    " where isnull(eventhalldtl.delflg,0) = 0 and eventid = '" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        eventhalldtlDTO obj = new eventhalldtlDTO();
                        obj.dtlid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["dtlid"]));
                        obj.hallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["hallid"]));
                        obj.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        obj.zonename= clsgen.Null2Str(dt.Rows[cnt]["zonename"]);
                        obj.zonearea = clsgen.Null2Str(dt.Rows[cnt]["zonearea"]);
                        obj.zonemanagerid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["zonemanagerid"]));
                        obj.zonemanager = clsgen.Null2Str(dt.Rows[cnt]["personname"]);

                        halldtl.Add(obj);
                    }
                }
                tpadto.halldtl = halldtl;
                List<eventinvdtlDTO> invdtl = new List<eventinvdtlDTO>();
                sqlstr = "";
                sqlstr = " select dtlid, invid, itemname, eventinvdtl.itemprice,noofqty,agencyid,agencyname from eventinvdtl inner join inventorymaster on (eventinvdtl.invid=inventorymaster.id) " +
                                    " inner join agencymaster on (eventinvdtl.agencyid=agencymaster.id) " +
                                    " where isnull(eventinvdtl.delflg,0) = 0 and eventid = '" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        eventinvdtlDTO obj = new eventinvdtlDTO();
                        obj.dtlid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["dtlid"]));
                        obj.invid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["invid"]));
                        obj.itemname = Convert.ToString(dt.Rows[cnt]["itemname"]);
                        obj.agencyid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["agencyid"]));
                        obj.agencyname = Convert.ToString(dt.Rows[cnt]["agencyname"]);
                        obj.noofqty = clsgen.Null2lng(dt.Rows[cnt]["noofqty"]);
                        obj.itemprice = clsgen.Null2Dbl(dt.Rows[cnt]["itemprice"]);
                        invdtl.Add(obj);
                    }
                }
                tpadto.invdtl = invdtl;

                return tpadto;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                throw;
            }
            return model;
        }
        
        public eventmasterdtl GetByDetailId(Guid Id)
        {
            eventmasterdtl model = new eventmasterdtl();
            string sqlstr = "";
            DataTable dt;
            GeneralEntity clsgen = new GeneralEntity();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {

                sqlstr = "";
                sqlstr = " select eventid,eventcode,typename as eventtype,categoryname,eventname,eventshname,eventtimezone,eventstartdate,eventenddate,eventstarttime,eventendtime,eventaddr,citymasterlist.cityname,citymasterlist.statename, " +
                            " citymasterlist.countryname,totalstall " +
                            " from eventmaster " +
                            " left join eventtypelist on (eventmaster.eventtype=eventtypelist.id) " +
                            " left join eventcategorylist on (eventmaster.eventcategory=eventcategorylist.id) " +
                            " left join citymasterlist on (eventmaster.cityid=citymasterlist.cityid) " +
                            " where eventmaster.eventid = '" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if(dt.Rows.Count>0)
                {
                    model.eventid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["eventid"]));
                    model.eventcode = clsgen.Null2Str(dt.Rows[0]["eventcode"]);
                    model.eventtype = clsgen.Null2Str(dt.Rows[0]["eventtype"]);
                    model.categoryname = clsgen.Null2Str(dt.Rows[0]["categoryname"]);
                    model.eventname = clsgen.Null2Str(dt.Rows[0]["eventname"]);
                    model.eventshname = clsgen.Null2Str(dt.Rows[0]["eventshname"]);
                    model.eventtimezone = clsgen.Null2Str(dt.Rows[0]["eventtimezone"]);
                    model.eventdate = Convert.ToDateTime(dt.Rows[0]["eventstartdate"]).ToString("dd/MM/yyyy") + " - " + Convert.ToDateTime(dt.Rows[0]["eventenddate"]).ToString("dd/MM/yyyy");
                    model.eventtime = Convert.ToDateTime(dt.Rows[0]["eventstarttime"]).ToString("HH:mm") + " - " + Convert.ToDateTime(dt.Rows[0]["eventendtime"]).ToString("HH:mm");
                    model.cityname = clsgen.Null2Str(dt.Rows[0]["cityname"]);
                    model.eventaddr = clsgen.Null2Str(dt.Rows[0]["eventaddr"]);
                    model.statename = clsgen.Null2Str(dt.Rows[0]["statename"]);
                    model.countryname = clsgen.Null2Str(dt.Rows[0]["countryname"]);
                    model.totalstall = clsgen.Null2lng(dt.Rows[0]["totalstall"]);
                    model.totalhall = 0;
                    model.bookingamt = 0;
                    model.recamt = 0;
                    model.pendamt = 0;

                    long totalstall = 0;
                    long totalbooking = 0;
                    long totalavail = 0;

                    totalstall = model.totalstall;
                    sqlstr = "";
                    sqlstr = " select count(*) as total from stallbooking where isnull(delflg,0) = 0 and eventid = '" + Id + "' ";
                    DataTable dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        totalbooking = clsgen.Null2lng(dt1.Rows[0]["total"]);
                    }

                    totalavail = clsgen.Null2lng(totalstall) - clsgen.Null2lng(totalbooking);

                    model.totalbooking = totalbooking;
                    model.totalavail = totalavail;
                    model.totalavail = totalavail;

                    sqlstr = "";
                    sqlstr = " select count(*) as totalhall from eventhalldtl where isnull(delflg,0) = 0 and eventid = '" + Id + "'  ";
                     dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if(dt1.Rows.Count > 0)
                    {
                        model.totalhall = clsgen.Null2lng(dt1.Rows[0]["totalhall"]);
                    }
                    
                    sqlstr = "";
                    sqlstr = " select sum(bookingamt) as bookingamt  from stallbooking where isnull(delflg,0) = 0 and eventid = '" + Id + "'  ";
                     dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if(dt1.Rows.Count > 0)
                    {
                        model.bookingamt = clsgen.Null2Dbl(dt1.Rows[0]["bookingamt"]);
                    }
                    
                    sqlstr = "";
                    sqlstr = " select sum(receiptamt) as receiptamt  from receiptentry where isnull(delflg,0) = 0 and eventid = '" + Id + "'  ";
                     dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if(dt1.Rows.Count > 0)
                    {
                        model.recamt = clsgen.Null2Dbl(dt1.Rows[0]["receiptamt"]);
                    }

                    model.pendamt = clsgen.Null2Dbl(model.bookingamt) - clsgen.Null2Dbl(model.recamt);

                    List<eventhalldetail> halldtl = new List<eventhalldetail>();

                    sqlstr = "";
                    sqlstr = " select dtlid, hallid, hallno,zonearea,zonename,zonemanagerid,zonemanagermaster.personname " +
                                        " from eventhalldtl inner join hallmaster on (eventhalldtl.hallid=hallmaster.id) " +
                                        " left join zonemanagermaster on (eventhalldtl.zonemanagerid=zonemanagermaster.id) " +
                                        " where isnull(eventhalldtl.delflg,0) = 0 and eventid = '" + Id + "' ";
                    dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        for (int cnt = 0; cnt < dt1.Rows.Count; cnt++)
                        {
                            eventhalldetail obj = new eventhalldetail();
                            obj.dtlid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["dtlid"]));
                            obj.hallid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["hallid"]));
                            obj.hallno = clsgen.Null2Str(dt1.Rows[cnt]["hallno"]);
                            obj.zonename = clsgen.Null2Str(dt1.Rows[cnt]["zonename"]);
                            obj.zonearea = clsgen.Null2Str(dt1.Rows[cnt]["zonearea"]);
                            obj.zonemanagerid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["zonemanagerid"]));
                            obj.zonemanager = clsgen.Null2Str(dt1.Rows[cnt]["personname"]);

                            halldtl.Add(obj);
                        }
                    }
                    
                    List<eventstalldetail> stalldtl = new List<eventstalldetail>();

                    sqlstr = "";
                    sqlstr = " select stallid,stallno,eventmaster.eventname,hallno,sectionname,stallsize,stalllayout   " +
                                        " from stallmaster " +
                                        " inner join eventmaster on (stallmaster.eventid=eventmaster.eventid) " +
                                        " inner join hallmaster on (stallmaster.hallid=hallmaster.id) " +
                                        " inner join sectionmaster on (stallmaster.sectionid=sectionmaster.id) " +
                                        " where isnull(stallmaster.delflg,0) = 0  and stallmaster.eventid = '" + Id + "' ";
                    dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        for (int cnt = 0; cnt < dt1.Rows.Count; cnt++)
                        {
                            eventstalldetail obj = new eventstalldetail();
                            obj.stallid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["stallid"]));
                            obj.stallno = clsgen.Null2Str(dt1.Rows[cnt]["stallno"]);
                            obj.hallno = clsgen.Null2Str(dt1.Rows[cnt]["hallno"]);
                            obj.sectionname = clsgen.Null2Str(dt1.Rows[cnt]["sectionname"]);
                            obj.stallsize = clsgen.Null2Str(dt1.Rows[cnt]["stallsize"]);
                            obj.stalllayout = clsgen.Null2Str(dt1.Rows[cnt]["stalllayout"]);

                            stalldtl.Add(obj);
                        }
                    }
                    
                    List<stallbookinglist> bookdtl = new List<stallbookinglist>();

                    sqlstr = "";
                    sqlstr = " select stallbooking.bookingid,bookingcode,bookingdate,clientname,contactperson,cityname,statename,eventname,hallno,sectionname,stallno,stallsize as area,bookingamt, isnull(receiptamt,0) as receiptamt , bookingamt-isnull(receiptamt,0) as pendamt      " +
                                        " from stallbooking " +
                                        " inner join stallmasterlist on (stallbooking.stallid = stallmasterlist.stallid) " +
                                        " inner join clientmasterlist on (stallbooking.clientid=clientmasterlist.clientid)  " +
                                        " left join (  select bookingid, sum(receiptamt) as receiptamt from receiptentry where isnull(delflg,0) =0 group by bookingid)  as receiptentry on (receiptentry.bookingid=stallbooking.bookingid) " +
                                        " where isnull(stallbooking.delflg,0) = 0  and stallbooking.eventid = '" + Id + "' ";
                    dt1 = clsgen.FillDataTable(sqlstr, "grp", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        for (int cnt = 0; cnt < dt1.Rows.Count; cnt++)
                        {
                            stallbookinglist data = new stallbookinglist();

                            data.bookingid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["bookingid"]));
                            data.bookingcode = clsgen.Null2Str(dt1.Rows[cnt]["bookingcode"]);
                            data.bookingdate = Convert.ToDateTime(dt1.Rows[cnt]["bookingdate"]);
                            data.bookingdt = Convert.ToDateTime(dt1.Rows[cnt]["bookingdate"]).ToString("dd/MM/yyyy");
                            data.clientname = clsgen.Null2Str(dt1.Rows[cnt]["clientname"]);
                            data.contactperson = clsgen.Null2Str(dt1.Rows[cnt]["contactperson"]);
                            data.cityname = clsgen.Null2Str(dt1.Rows[cnt]["cityname"]);
                            data.statename = clsgen.Null2Str(dt1.Rows[cnt]["statename"]);
                            data.eventname = clsgen.Null2Str(dt1.Rows[cnt]["eventname"]);
                            data.hallno = clsgen.Null2Str(dt1.Rows[cnt]["hallno"]);
                            data.sectionname = clsgen.Null2Str(dt1.Rows[cnt]["sectionname"]);
                            data.stallno = clsgen.Null2Str(dt1.Rows[cnt]["stallno"]);
                            data.area = clsgen.Null2Str(dt1.Rows[cnt]["area"]);
                            data.bookingamt = clsgen.Null2Dbl(dt1.Rows[cnt]["bookingamt"]);
                            data.receiptamt = clsgen.Null2Dbl(dt1.Rows[cnt]["receiptamt"]);
                            data.pendamt = clsgen.Null2Dbl(dt1.Rows[cnt]["pendamt"]);

                            bookdtl.Add(data);
                        }
                    }

                    model.halldtl = halldtl;
                    model.stalldtl = stalldtl;
                    model.bookdtl = bookdtl;

                }


            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                throw;
            }
            return model;
        }

        public IEnumerable<eventmasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<eventmasterlist> data = new List<eventmasterlist>();

                sqlstr = "";
                sqlstr = " select * from eventmasterlist order by eventname ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        eventmasterlist obj = new eventmasterlist();

                        obj.eventid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["eventid"]));
                        obj.eventcode = clsgen.Null2Str(dt.Rows[cnt]["eventcode"]);
                        obj.eventtype = Convert.ToString(dt.Rows[cnt]["eventtype"]);
                        obj.categoryname = Convert.ToString(dt.Rows[cnt]["categoryname"]);
                        obj.eventname = Convert.ToString(dt.Rows[cnt]["eventname"]);
                        obj.eventshname = Convert.ToString(dt.Rows[cnt]["eventshname"]);
                        obj.eventdate = Convert.ToDateTime(dt.Rows[cnt]["eventstartdate"]).ToString("dd/MM/yyyy") + " - " + Convert.ToDateTime(dt.Rows[cnt]["eventenddate"]).ToString("dd/MM/yyyy");
                        obj.eventtime = Convert.ToDateTime(dt.Rows[cnt]["eventstarttime"]).ToString("HH:mm") + " - " + Convert.ToDateTime(dt.Rows[cnt]["eventendtime"]).ToString("HH:mm");
                        obj.cityname = Convert.ToString(dt.Rows[cnt]["cityname"]);
                        obj.statename = Convert.ToString(dt.Rows[cnt]["statename"]);
                        obj.countryname = Convert.ToString(dt.Rows[cnt]["countryname"]);
                        obj.totalstall = clsgen.Null2lng(dt.Rows[cnt]["totalstall"]);

                        data.Add(obj);

                    }
                }

                return data;

            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);

                throw;
            }
        }

        public int SaveData(eventmasterDTO entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            try
            {
                string pid = "";
                Guid tblid1 = Guid.Empty;


                if (entity.eventid == Guid.Empty)
                {

                    int count = _Context.eventmaster.Where(c => c.eventname == entity.eventname).Count();
                    if (count == 0)
                    {
                        var tpa = new eventmaster()
                        {
                            eventid = Guid.NewGuid(),
                            eventcode = entity.eventcode,
                            eventtype = entity.eventtype,
                            eventcategory = entity.eventcategory,
                            eventname = entity.eventname,
                            eventshname = entity.eventshname,
                            eventtimezone = entity.eventtimezone,
                            eventstartdate = entity.eventstartdate,
                            eventenddate = entity.eventenddate,
                            eventstarttime = entity.eventstarttime,
                            eventendtime = entity.eventendtime,
                            eventaddr = entity.eventaddr,
                            cityid = entity.cityid,
                            stateid = entity.stateid,
                            countryid = entity.countryid,
                            totalstall = entity.totalstall,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                            syncflg = 0,
                        };

                        _Context.Add(tpa);
                        _Context.SaveChanges();
                        output = 1;
                    }
                    else
                    {
                        output = 2;
                    }
                }
                else
                {
                    int count = _Context.eventmaster.Where(c => c.eventname == entity.eventname && c.eventid != entity.eventid).Count();
                    if (count == 0)
                    {
                        var tpa = _Context.eventmaster.Where(c => c.eventid == entity.eventid).FirstOrDefault();
                        tpa.eventcode = entity.eventcode;
                        tpa.eventtype = entity.eventtype;
                        tpa.eventcategory = entity.eventcategory;
                        tpa.eventname = entity.eventname;
                        tpa.eventshname = entity.eventshname;
                        tpa.eventtimezone = entity.eventtimezone;
                        tpa.eventstartdate = entity.eventstartdate;
                        tpa.eventenddate = entity.eventenddate;
                        tpa.eventstarttime = entity.eventstarttime;
                        tpa.eventendtime = entity.eventendtime;
                        tpa.eventaddr = entity.eventaddr;
                        tpa.cityid = entity.cityid;
                        tpa.stateid = entity.stateid;
                        tpa.countryid = entity.countryid;
                        tpa.totalstall = entity.totalstall;
                        tpa.updatedby = entity.updatedby;
                        tpa.updateddatetime = DateTime.Now;
                        tpa.delflg = false;
                        tpa.syncflg = 1;

                        _Context.SaveChanges();
                        output = 1;
                    }
                    else
                    {
                        output = 2;
                    }
                }


                string deletedtldata_1 = "";
                string deletedtldata_2 = "";

                if (entity.halldtl != null)
                {
                    foreach (var item in entity.halldtl)
                    {
                        if (item.dtlid == Guid.Empty)
                        {
                            tblid1 = Guid.NewGuid();
                            deletedtldata_1 += "'" + tblid1 + "', ";

                            sqlstr = "";
                            sqlstr = " insert into eventhalldtl (dtlid,eventid,hallid,addedby,addeddate,delflg,zonename,zonearea,zonemanagerid) values ( " +
                                "   '" + tblid1 + "', '" + entity.eventid + "', '" + item.hallid + "', '" + entity.addedby + "', '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "', '0', " +
                                " '" + item.zonename + "', '" + item.zonearea + "', '" + item.zonemanagerid + "' ) ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);
                        }
                        else
                        {
                            deletedtldata_1 += "'" + item.dtlid + "', ";

                            sqlstr = "";
                            sqlstr = "";
                            sqlstr = " update eventhalldtl set hallid = '" + item.hallid + "', " +
                                        " zonename = '" + item.zonename + "',zonearea = '" + item.zonearea + "' ,zonemanagerid = '" + item.zonemanagerid + "' , " +
                                        " updatedby = '" + entity.addedby + "',  " +
                                        " updateddatetime = '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                        " where dtlid = '" + item.dtlid + "' and eventid = '" + entity.eventid + "' ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                        }
                    }
                }


                if (entity.invdtl != null)
                {
                    foreach (var item in entity.invdtl)
                    {
                        if (item.dtlid == Guid.Empty)
                        {
                            tblid1 = Guid.NewGuid();
                            deletedtldata_2 += "'" + tblid1 + "', ";

                            sqlstr = "";
                            sqlstr = " insert into eventinvdtl (dtlid,eventid,invid,noofqty,addedby,addeddate,delflg,agencyid,itemprice) values ( " +
                                "   '" + tblid1 + "', '" + entity.eventid + "', '" + item.invid + "', '" + clsgen.Null2lng( item.noofqty) + "', '" + entity.addedby + "', '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "', " +
                                " '0', '" + item.agencyid + "', '" + clsgen.Null2Dbl( item.itemprice) + "') ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                        }
                        else
                        {
                            deletedtldata_2 += "'" + item.dtlid + "', ";

                            sqlstr = "";
                            sqlstr = " update eventinvdtl set invid = '" + item.invid + "', noofqty = '" + clsgen.Null2lng(item.noofqty) + "', " +
                                        " agencyid='" + item.agencyid + "', itemprice='" + clsgen.Null2Dbl( item.itemprice) + "', " +
                                        " updatedby = '" + entity.addedby + "', updateddatetime = '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                        " where dtlid = '" + item.dtlid + "' and eventid = '" + entity.eventid + "' ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                        }
                    }
                }

                if (!String.IsNullOrEmpty(deletedtldata_1))
                {
                    deletedtldata_1 = deletedtldata_1.Remove(deletedtldata_1.Length - 2, 1);

                    sqlstr = "";
                    sqlstr = " update eventhalldtl set delflg = 1, delby = '" + entity.addedby + "', " +
                                        " deldatetime = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' " +
                                        " where  dtlid not in  (" + Convert.ToString(deletedtldata_1) + ")  " +
                                        " and eventid = '" + entity.eventid + "' ";
                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                }

                if (!String.IsNullOrEmpty(deletedtldata_2))
                {
                    deletedtldata_2 = deletedtldata_2.Remove(deletedtldata_2.Length - 2, 1);

                    sqlstr = "";
                    sqlstr = " update eventinvdtl set delflg = 1, delby = '" + entity.addedby + "', " +
                                        " deldatetime = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' " +
                                        " where  dtlid not in  (" + Convert.ToString(deletedtldata_2) + ")  " +
                                        " and eventid = '" + entity.eventid + "' ";
                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                }

            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                Console.WriteLine(ex.Message.ToString());
                return -1;
                throw;
            }
            return 1;
        }

    }
}
