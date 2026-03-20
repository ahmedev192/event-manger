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
    public class receiptentryRepository : IreceiptentryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public receiptentryRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("receiptentry", "receiptid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public receiptentryDTO GetById(Guid Id)
        {
            receiptentryDTO model = new receiptentryDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                receiptentryDTO receiptentrydto = new receiptentryDTO();

                sqlstr = "";
                sqlstr = " select * from receiptentry where isnull(delflg,0) = 0 and receiptid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "receiptentry", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        receiptentrydto.receiptid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["receiptid"]));
                        receiptentrydto.receiptcode = clsgen.Null2Str(dt.Rows[cnt]["receiptcode"]);
                        receiptentrydto.receiptcode1 = clsgen.Null2lng(dt.Rows[cnt]["receiptcode1"]);
                        receiptentrydto.receiptdate = Convert.ToDateTime(dt.Rows[cnt]["receiptdate"]);
                        receiptentrydto.receipttime = Convert.ToDateTime(dt.Rows[cnt]["receipttime"]);
                        receiptentrydto.bookingid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["bookingid"]));
                        receiptentrydto.clientid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["clientid"]));
                        receiptentrydto.eventid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["eventid"]));
                        receiptentrydto.stallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stallid"]));
                        receiptentrydto.receiptamt = clsgen.Null2Dbl(dt.Rows[cnt]["receiptamt"]);
                        receiptentrydto.paymentmode = clsgen.Null2Str(dt.Rows[cnt]["paymentmode"]);
                        receiptentrydto.transacitonno = clsgen.Null2Str(dt.Rows[cnt]["transacitonno"]);
                        receiptentrydto.transactiondate = Convert.ToDateTime(dt.Rows[cnt]["transactiondate"]);
                        receiptentrydto.bankname = clsgen.Null2Str(dt.Rows[cnt]["bankname"]);
                        receiptentrydto.remarks = clsgen.Null2Str(dt.Rows[cnt]["remarks"]);
                    }
                }

                return receiptentrydto;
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

        public IEnumerable<receiptentrylist> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<receiptentrylist> receiptentrydto = new List<receiptentrylist>();

                sqlstr = "";
                sqlstr = " select * from receiptentrylist " +
                                    "  where receiptdate >= '" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and receiptdate <= '" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "' " +
                                    " order by receiptdate desc ";
                dt = clsgen.FillDataTable(sqlstr, "receiptentry", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        receiptentrylist data = new receiptentrylist();

                        data.receiptid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["receiptid"]));
                        data.receiptcode = clsgen.Null2Str(dt.Rows[cnt]["receiptcode"]);
                        data.receiptdate = Convert.ToDateTime(dt.Rows[cnt]["receiptdate"]);
                        data.receiptdt = Convert.ToDateTime(dt.Rows[cnt]["receiptdate"]).ToString("dd/MM/yyyy");
                        data.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        data.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        data.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        data.bookingamt = clsgen.Null2Dbl(dt.Rows[cnt]["bookingamt"]);
                        data.receiptamt = clsgen.Null2Dbl(dt.Rows[cnt]["receiptamt"]);
                        data.paymentmode = clsgen.Null2Str(dt.Rows[cnt]["paymentmode"]);

                        receiptentrydto.Add(data);

                    }
                }

                return receiptentrydto;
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
        
        public IEnumerable<stallbookinglist> GetAllPendRecList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<stallbookinglist> receiptentrydto = new List<stallbookinglist>();

                sqlstr = "";
                sqlstr = " select * from stallbookinglist where isnull(pendamt,0) > 0 ";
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

                        receiptentrydto.Add(data);

                    }
                }

                return receiptentrydto;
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

        public int SaveData(receiptentryDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.receiptid == Guid.Empty)
                {

                    Guid hallid = Guid.Empty;
                    string eventcode = "REC";
                    string receiptcode = "";

                    long receiptcode1 = clsgen.GetMaxValueId("receiptentry", "receiptcode1", constr);

                    receiptcode = eventcode + "/" + receiptcode1;

                    var receiptentry = new receiptentry()
                    {
                        receiptid = Guid.NewGuid(),
                        receiptcode = receiptcode,
                        receiptcode1 = receiptcode1,
                        receiptdate = entity.receiptdate,
                        receipttime = entity.receipttime,
                        bookingid = entity.bookingid,
                        clientid = entity.clientid,
                        eventid = entity.eventid,
                        stallid = entity.stallid,
                        receiptamt = entity.receiptamt,
                        paymentmode = entity.paymentmode,
                        transacitonno = entity.transacitonno,
                        transactiondate = entity.transactiondate,
                        bankname = entity.bankname,
                        remarks = entity.remarks,
                        addedby = entity.addedby,
                        addeddate = DateTime.Now,
                        delflg = false,
                        syncflg = 0,
                    };
                    _Context.Add(receiptentry);
                    _Context.SaveChanges();
                    output = 1;
                }
                else
                {

                    var receiptentry = _Context.receiptentry.Where(c => c.receiptid == entity.receiptid).FirstOrDefault();
                    receiptentry.receiptdate = entity.receiptdate;
                    receiptentry.receipttime = entity.receipttime;
                    receiptentry.bookingid = entity.bookingid;
                    receiptentry.clientid = entity.clientid;
                    receiptentry.eventid = entity.eventid;
                    receiptentry.stallid = entity.stallid;
                    receiptentry.receiptamt = entity.receiptamt;
                    receiptentry.paymentmode = entity.paymentmode;
                    receiptentry.transacitonno = entity.transacitonno;
                    receiptentry.transactiondate = entity.transactiondate;
                    receiptentry.bankname = entity.bankname;
                    receiptentry.remarks = entity.remarks;
                    receiptentry.updatedby = entity.updatedby;
                    receiptentry.updateddatetime = DateTime.Now;
                    receiptentry.syncflg = 1;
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
