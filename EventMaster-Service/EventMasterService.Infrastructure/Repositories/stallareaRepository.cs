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
    public class stallareaRepository : IstallareaRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public stallareaRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("stallarea", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public stallareaDTO GetById(Guid Id)
        {
            stallareaDTO model = new stallareaDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                var tpa = _Context.stallarea.Where(c => c.id == Id).FirstOrDefault();
                var tpadto = _mapper.Map<stallareaDTO>(tpa);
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

        public IEnumerable<stallarealist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<stallarealist> data = new List<stallarealist>();

                sqlstr = "";
                sqlstr = " select * from stallarealist order by area ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        stallarealist obj = new stallarealist();

                        obj.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        obj.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        obj.area = Convert.ToString(dt.Rows[cnt]["area"]);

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

        public int SaveData(stallareaDTO entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                string pid = "";


                if (entity.id == Guid.Empty)
                {

                    int count = _Context.stallarea.Where(c => c.area == entity.area).Count();
                    if (count == 0)
                    {
                        long codes = clsgen.GetMaxValueId("stallarea", "code", constr);

                        var tpa = new stallarea()
                        {
                            id = Guid.NewGuid(),
                            code = codes,
                            area = entity.area,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                            syncflg=0,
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
                    int count = _Context.stallarea.Where(c => c.area == entity.area && c.id != entity.id).Count();
                    if (count == 0)
                    {
                        var tpa = _Context.stallarea.Where(c => c.id == entity.id).FirstOrDefault();
                        tpa.area = entity.area;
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
