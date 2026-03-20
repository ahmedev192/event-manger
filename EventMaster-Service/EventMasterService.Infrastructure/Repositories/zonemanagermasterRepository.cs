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
    public class zonemanagermasterRepository : IzonemanagermasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public zonemanagermasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("zonemanagermaster", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public zonemanagermasterDTO GetById(Guid Id)
        {
            zonemanagermasterDTO model = new zonemanagermasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                zonemanagermasterDTO zonemanagermasterdto = new zonemanagermasterDTO();

                sqlstr = "";
                sqlstr = " select * from zonemanagermaster " +
                                "  where isnull(zonemanagermaster.delflg,0) = 0 and zonemanagermaster.id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "zonemanagermaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        zonemanagermasterdto.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        zonemanagermasterdto.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        zonemanagermasterdto.personname = clsgen.Null2Str(dt.Rows[cnt]["personname"]);
                        zonemanagermasterdto.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        zonemanagermasterdto.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        zonemanagermasterdto.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);
                    }
                }

                return zonemanagermasterdto;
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

        public IEnumerable<zonemanagermasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<zonemanagermasterlist> zonemanagermasterdto = new List<zonemanagermasterlist>();

                sqlstr = "";
                sqlstr = " select* from zonemanagermasterlist  ";
                dt = clsgen.FillDataTable(sqlstr, "zonemanagermaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        zonemanagermasterlist data = new zonemanagermasterlist();

                        data.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        data.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        data.personname = clsgen.Null2Str(dt.Rows[cnt]["personname"]);
                        data.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        data.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        data.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        zonemanagermasterdto.Add(data);

                    }
                }

                return zonemanagermasterdto;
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

        public int SaveData(zonemanagermasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.id == Guid.Empty)
                {
                    int count = _Context.zonemanagermaster.Where(c => c.personname == entity.personname & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var zonemanagermaster = new zonemanagermaster()
                        {
                            id = Guid.NewGuid(),
                            code = entity.code,
                            personname = entity.personname,
                            contactno = entity.contactno,
                            emailid = entity.emailid,
                            recstatus = entity.recstatus,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };
                        _Context.Add(zonemanagermaster);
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
                    int count = _Context.zonemanagermaster.Where(c => c.personname == entity.personname && c.id != entity.id).Count();
                    if (count == 0)
                    {
                        var zonemanagermaster = _Context.zonemanagermaster.Where(c => c.id == entity.id).FirstOrDefault();
                        zonemanagermaster.code = entity.code;
                        zonemanagermaster.personname = entity.personname;
                        zonemanagermaster.contactno = entity.contactno;
                        zonemanagermaster.emailid = entity.emailid;
                        zonemanagermaster.recstatus = entity.recstatus;
                        zonemanagermaster.updatedby = entity.updatedby;
                        zonemanagermaster.updateddatetime = DateTime.Now;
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
