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
    public class hallmasterRepository : IhallmasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public hallmasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("hallmaster", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public hallmasterDTO GetById(Guid Id)
        {
            hallmasterDTO model = new hallmasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                hallmasterDTO hallmasterdto = new hallmasterDTO();

                sqlstr = "";
                sqlstr = " select * from hallmaster where isnull(delflg,0) = 0 and id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "hallmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        hallmasterdto.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        hallmasterdto.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        hallmasterdto.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);
                    }
                }

                return hallmasterdto;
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

        public IEnumerable<hallmasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<hallmasterlist> hallmasterdto = new List<hallmasterlist>();

                sqlstr = "";
                sqlstr = " select * from hallmasterlist  ";
                dt = clsgen.FillDataTable(sqlstr, "hallmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        hallmasterlist data = new hallmasterlist();

                        data.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        data.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        data.hallno = clsgen.Null2Str(dt.Rows[cnt]["hallno"]);

                        hallmasterdto.Add(data);

                    }
                }

                return hallmasterdto;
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

        public int SaveData(hallmasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.id == Guid.Empty)
                {
                    int count = _Context.hallmaster.Where(c => c.hallno == entity.hallno.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var hallmaster = new hallmaster()
                        {
                            id = Guid.NewGuid(),
                            code = entity.code,
                            hallno = entity.hallno.Trim(),
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                            syncflg=0,
                        };
                        _Context.Add(hallmaster);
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
                    int count = _Context.hallmaster.Where(c => c.hallno == entity.hallno.Trim() && c.id != entity.id).Count();
                    if (count == 0)
                    {
                        var hallmaster = _Context.hallmaster.Where(c => c.id == entity.id).FirstOrDefault();
                        hallmaster.code = entity.code;
                        hallmaster.hallno = entity.hallno.Trim();
                        hallmaster.updatedby = entity.updatedby;
                        hallmaster.updateddatetime = DateTime.Now;
                        hallmaster.syncflg = 1;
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
