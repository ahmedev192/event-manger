using AutoMapper;
using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Core.Entities;
using EventMasterService.Infrastructure.Entity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace EventMasterService.Infrastructure.Repositories
{
    public class stallbookingRepository : IstallbookingRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public stallbookingRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public int Delete(DeleteDTO delentity)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {

                GeneralEntity clsgen = new GeneralEntity();
                clsgen.DeleteData("stallbooking", "bookingid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public stallbookingDTO GetById(Guid Id)
        {
            stallbookingDTO model = new stallbookingDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                stallbookingDTO stallbookingdto = new stallbookingDTO();

                sqlstr = "";
                sqlstr = " select stallbooking.bookingid,bookingcode,bookingcode1,bookingdate,stallbooking.clientid,clientname,contactperson,cityname,statename,eventid,eventname,hallno,sectionname,stallbooking.stallid,stallno,stallsize as area, " +
                                    " bookingamt, isnull(receiptamt,0) as receiptamt , bookingamt-isnull(receiptamt,0) as pendamt  " +
                                    " from stallbooking   " +
                                    " inner join stallmasterlist on (stallbooking.stallid = stallmasterlist.stallid)   " +
                                    " inner join clientmasterlist on (stallbooking.clientid=clientmasterlist.clientid)   " +
                                    " left join (  select bookingid, sum(receiptamt) as receiptamt from receiptentry where isnull(delflg,0) =0 group by bookingid)  as receiptentry on (receiptentry.bookingid=stallbooking.bookingid) " +
                                    "  where isnull(stallbooking.delflg,0) = 0 and stallbooking.bookingid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "stallbooking", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        stallbookingdto.bookingid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["bookingid"]));
                        stallbookingdto.bookingcode = clsgen.Null2Str(dt.Rows[cnt]["bookingcode"]);
                        stallbookingdto.bookingcode1 = clsgen.Null2lng(dt.Rows[cnt]["bookingcode1"]);
                        stallbookingdto.bookingdate = Convert.ToDateTime(dt.Rows[cnt]["bookingdate"]);
                        stallbookingdto.clientid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["clientid"]));

                        stallbookingdto.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        stallbookingdto.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        stallbookingdto.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        stallbookingdto.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);

                        stallbookingdto.eventid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["eventid"]));
                        stallbookingdto.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        stallbookingdto.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        stallbookingdto.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);

                        stallbookingdto.stallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stallid"]));
                        stallbookingdto.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        stallbookingdto.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);

                        stallbookingdto.bookingamt = clsgen.Null2Dbl(dt.Rows[cnt]["bookingamt"]);
                        stallbookingdto.receiptamt = clsgen.Null2Dbl(dt.Rows[cnt]["receiptamt"]);
                        stallbookingdto.pendamt = clsgen.Null2Dbl(dt.Rows[cnt]["pendamt"]);
                    }
                }

                return stallbookingdto;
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

        public IEnumerable<stallbookinglist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<stallbookinglist> stallbookingdto = new List<stallbookinglist>();

                sqlstr = "";
                sqlstr = " select * from stallbookinglist ";
                dt = clsgen.FillDataTable(sqlstr, "stallbooking", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        stallbookinglist data = new stallbookinglist();

                        data.bookingid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["bookingid"]));
                        data.bookingcode = clsgen.Null2Str(dt.Rows[cnt]["bookingcode"]);
                        data.bookingdate = Convert.ToDateTime(dt.Rows[cnt]["bookingdate"]);
                        data.bookingdt = Convert.ToDateTime(dt.Rows[cnt]["bookingdate"]).ToString("dd/MM/yyyy");
                        data.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        data.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        data.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        data.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        data.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);
                        data.bookingamt = clsgen.Null2Dbl(dt.Rows[cnt]["bookingamt"]);
                        data.receiptamt = clsgen.Null2Dbl(dt.Rows[cnt]["receiptamt"]);
                        data.pendamt = clsgen.Null2Dbl(dt.Rows[cnt]["pendamt"]);

                        stallbookingdto.Add(data);

                    }
                }

                return stallbookingdto;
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
        
        public IEnumerable<stallbookinglist> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<stallbookinglist> stallbookingdto = new List<stallbookinglist>();

                sqlstr = "";
                sqlstr = " select * from stallbookinglist " +
                                    "  where bookingdate >= '" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and bookingdate <= '" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "' " +
                                    " order by bookingdate desc ";
                dt = clsgen.FillDataTable(sqlstr, "stallbooking", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        stallbookinglist data = new stallbookinglist();

                        data.bookingid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["bookingid"]));
                        data.bookingcode = clsgen.Null2Str(dt.Rows[cnt]["bookingcode"]);
                        data.bookingdate = Convert.ToDateTime(dt.Rows[cnt]["bookingdate"]);
                        data.bookingdt = Convert.ToDateTime(dt.Rows[cnt]["bookingdate"]).ToString("dd/MM/yyyy");
                        data.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        data.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        data.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        data.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        data.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);
                        data.bookingamt = clsgen.Null2Dbl(dt.Rows[cnt]["bookingamt"]);
                        data.receiptamt = clsgen.Null2Dbl(dt.Rows[cnt]["receiptamt"]);
                        data.pendamt = clsgen.Null2Dbl(dt.Rows[cnt]["pendamt"]);

                        stallbookingdto.Add(data);

                    }
                }

                return stallbookingdto;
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

        public int SaveData(stallbookingDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.bookingid == Guid.Empty)
                {

                    Guid hallid = Guid.Empty;
                    string eventcode = "";
                    string hallcode = "";
                    string stallcode = "";
                    string bookingcode = "";

                    var event1 = _Context.eventmaster.Where(c => c.eventid == entity.eventid).FirstOrDefault();
                    if (event1 != null)
                    {
                        eventcode = event1.eventcode;
                    }

                    var stall1 = _Context.stallmaster.Where(c => c.stallid == entity.stallid).FirstOrDefault();
                    if (stall1 != null)
                    {
                        stallcode = stall1.stallno;
                        hallid = stall1.hallid;
                    }

                    if (hallid != Guid.Empty)
                    {
                        var hall1 = _Context.hallmaster.Where(c => c.id == hallid).FirstOrDefault();
                        if (hall1 != null)
                        {
                            hallcode = hall1.hallno;
                        }
                    }

                    long bookingcode1 = clsgen.GetMaxValueId("stallbooking", "bookingcode1", constr);

                    bookingcode = eventcode + "/" + hallcode + "/" + stallcode + "/" + bookingcode1;

                    var stallbooking = new stallbooking()
                    {
                        bookingid = Guid.NewGuid(),
                        bookingcode = bookingcode,
                        bookingcode1 = bookingcode1,
                        bookingdate = entity.bookingdate,
                        clientid = entity.clientid,
                        eventid = entity.eventid,
                        stallid = entity.stallid,
                        sectiontype=entity.sectiontype,
                        bookingamt = entity.bookingamt,
                        addedby = entity.addedby,
                        addeddate = DateTime.Now,
                        delflg = false,
                        syncflg = 0,
                    };
                    _Context.Add(stallbooking);
                    _Context.SaveChanges();
                    output = 1;
                }
                else
                {

                    var stallbooking = _Context.stallbooking.Where(c => c.bookingid == entity.bookingid).FirstOrDefault();
                    stallbooking.bookingdate = entity.bookingdate;
                    stallbooking.clientid = entity.clientid;
                    stallbooking.eventid = entity.eventid;
                    stallbooking.stallid = entity.stallid;
                    stallbooking.sectiontype = entity.sectiontype;
                    stallbooking.bookingamt = entity.bookingamt;
                    stallbooking.updatedby = entity.updatedby;
                    stallbooking.updateddatetime = DateTime.Now;
                    stallbooking.syncflg = 1;
                    _Context.SaveChanges();
                    output = 1;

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
                return -1;
                throw;
            }
            return output;
        }

    }
}
