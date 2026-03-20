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
    public class stallmasterRepository : IstallmasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public stallmasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("stallmaster", "stallid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public stallmasterDTO GetById(Guid Id)
        {
            stallmasterDTO model = new stallmasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                stallmasterDTO stallmasterdto = new stallmasterDTO();

                sqlstr = "";
                sqlstr = " select * from stallmaster  where stallid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "stallmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        stallmasterdto.stallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stallid"]));
                        stallmasterdto.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);

                        stallmasterdto.eventid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["eventid"]));
                        stallmasterdto.hallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["hallid"]));
                        stallmasterdto.sectionid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["sectionid"]));

                        stallmasterdto.stallsize = clsgen.Null2Str(dt.Rows[cnt]["stallsize"]);
                        stallmasterdto.stallsize1 = clsgen.Null2lng(dt.Rows[cnt]["stallsize1"]);
                        stallmasterdto.stallsize2 = clsgen.Null2lng(dt.Rows[cnt]["stallsize2"]);
                        stallmasterdto.stalllayout = clsgen.Null2Str(dt.Rows[cnt]["stalllayout"]);

                    }
                }

                return stallmasterdto;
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

        public IEnumerable<stallmasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<stallmasterlist> stallmasterdto = new List<stallmasterlist>();

                sqlstr = "";
                sqlstr = " select * from stallmasterlist ";
                dt = clsgen.FillDataTable(sqlstr, "stallmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        stallmasterlist data = new stallmasterlist();

                        data.stallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stallid"]));
                        data.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        data.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        data.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        data.stallsize = clsgen.Null2Str(dt.Rows[cnt]["stallsize"]);
                        data.stalllayout = clsgen.Null2Str(dt.Rows[cnt]["stalllayout"]);

                        stallmasterdto.Add(data);

                    }
                }

                return stallmasterdto;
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
        
        public IEnumerable<stallmasterlist> GetStallByEvent(Guid id, Guid bookingid)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<stallmasterlist> stallmasterdto = new List<stallmasterlist>();

                sqlstr = "";

                //if(bookingid != Guid.Empty)
                //{
                //    sqlstr = " select stallmasterlist.* from stallmasterlist " +
                //                    " inner join stallmaster on (stallmasterlist.stallid=stallmaster.stallid) " +
                //                    " where stallmaster.eventid = '" + id + "' and " +
                //                    " stallmasterlist.stallid not in (select stallid from stallbooking where eventid = '" + id + "' and bookingid <> '" + bookingid + "') " +
                //                    " order by stallmasterlist.stallno ";
                //}
                //else
                //{ 
                //sqlstr = " select stallmasterlist.* from stallmasterlist " +
                //                " inner join stallmaster on (stallmasterlist.stallid=stallmaster.stallid) " +
                //                " where stallmaster.eventid = '" + id + "' and " +
                //                " stallmasterlist.stallid not in (select stallid from stallbooking where eventid = '" + id + "' ) " +
                //                " order by stallmasterlist.stallno  ";
                //}


                sqlstr = " select stallmasterlist.* from stallmasterlist " +
                                " inner join stallmaster on (stallmasterlist.stallid=stallmaster.stallid) " +
                                " where stallmaster.eventid = '" + id + "' " +
                                " order by stallmasterlist.stallno  ";

                dt = clsgen.FillDataTable(sqlstr, "stallmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        stallmasterlist data = new stallmasterlist();

                        data.stallid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stallid"]));
                        data.stallno = clsgen.Null2Str(dt.Rows[cnt]["stallno"]);
                        data.eventname = clsgen.Null2Str(dt.Rows[cnt]["eventname"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                        data.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        data.stallsize = clsgen.Null2Str(dt.Rows[cnt]["stallsize"]);
                        data.stalllayout = clsgen.Null2Str(dt.Rows[cnt]["stalllayout"]);

                        stallmasterdto.Add(data);

                    }
                }

                return stallmasterdto;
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

        public int SaveData(stallmasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.stallid == Guid.Empty)
                {
                    int count = _Context.stallmaster.Where(c => c.stallno == entity.stallno & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var stallmaster = new stallmaster()
                        {
                            stallid = Guid.NewGuid(),
                            stallno = entity.stallno,
                            eventid = entity.eventid,
                            hallid = entity.hallid,
                            sectionid = entity.sectionid,
                            stallsize= entity.stallsize,
                            stallsize1 = entity.stallsize1,
                            stallsize2 = entity.stallsize2,
                            stalllayout = entity.stalllayout,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                            syncflg=0,
                        };
                        _Context.Add(stallmaster);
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
                    int count = _Context.stallmaster.Where(c => c.stallno == entity.stallno && c.stallid != entity.stallid).Count();
                    if (count == 0)
                    {
                        var stallmaster = _Context.stallmaster.Where(c => c.stallid == entity.stallid).FirstOrDefault();
                        stallmaster.stallno = entity.stallno;
                        stallmaster.eventid = entity.eventid;
                        stallmaster.hallid = entity.hallid;
                        stallmaster.sectionid = entity.sectionid;
                        stallmaster.stallsize = entity.stallsize;
                        stallmaster.stallsize1 = entity.stallsize1;
                        stallmaster.stallsize2 = entity.stallsize2;
                        stallmaster.stalllayout = entity.stalllayout;

                        stallmaster.updatedby = entity.updatedby;
                        stallmaster.updateddatetime = DateTime.Now;
                        stallmaster.syncflg = 1;
                        _Context.SaveChanges();
                        output = 1;
                    }
                    else
                    {
                        output = 2;
                    }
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
