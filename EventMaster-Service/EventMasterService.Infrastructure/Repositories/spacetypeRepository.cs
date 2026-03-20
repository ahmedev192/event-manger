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
    public class spacetypeRepository : IspacetypeRepository
    {
        GeneralEntity clsgen = new GeneralEntity();
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public spacetypeRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("spacetype", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

                output = 1;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = clsgen.Null2Str(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = clsgen.Null2Str(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(clsgen.Null2Str(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                return -1;
                throw;
            }
            return output;
        }

        public spacetypeDTO GetById(Guid Id)
        {
            spacetypeDTO model = new spacetypeDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                var tpa = _Context.spacetype.Where(c => c.id == Id).FirstOrDefault();
                var tpadto = _mapper.Map<spacetypeDTO>(tpa);
                return tpadto;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = clsgen.Null2Str(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = clsgen.Null2Str(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(clsgen.Null2Str(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                throw;
            }
            return model;
        }

        public IEnumerable<spacetypelist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<spacetypelist> data = new List<spacetypelist>();

                sqlstr = "";
                sqlstr = " select * from spacetypelist order by sectionname ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        spacetypelist obj = new spacetypelist();

                        obj.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        obj.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        obj.sectionname = clsgen.Null2Str(dt.Rows[cnt]["sectionname"]);
                        obj.rawspacecost = clsgen.Null2Dbl(dt.Rows[cnt]["rawspacecost"]);
                        obj.shellspacecost = clsgen.Null2Dbl(dt.Rows[cnt]["shellspacecost"]);
                        obj.packagecost = clsgen.Null2Dbl(dt.Rows[cnt]["packagecost"]);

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
                string errForm = clsgen.Null2Str(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = clsgen.Null2Str(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(clsgen.Null2Str(ex.Message.ToString()), frmname, errForm, constr, IdVal);

                throw;
            }
        }

        public int SaveData(spacetypeDTO entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                string pid = "";


                if (entity.id == Guid.Empty)
                {

                        long codes = clsgen.GetMaxValueId("spacetype", "code", constr);

                        var tpa = new spacetype()
                        {
                            id = Guid.NewGuid(),
                            code = codes,
                            sectionid = entity.sectionid,
                            rawspacecost = entity.rawspacecost,
                            shellspacecost = entity.shellspacecost,
                            packagecost = entity.packagecost,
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
                        var tpa = _Context.spacetype.Where(c => c.id == entity.id).FirstOrDefault();
                        tpa.sectionid = entity.sectionid;
                        tpa.rawspacecost = entity.rawspacecost;
                        tpa.shellspacecost = entity.shellspacecost;
                        tpa.packagecost = entity.packagecost;
                        tpa.updatedby = entity.updatedby;
                        tpa.updateddatetime = DateTime.Now;
                        tpa.delflg = false;
                        tpa.syncflg = 1;

                        _Context.SaveChanges();
                        output = 1;
                }
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = clsgen.Null2Str(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = clsgen.Null2Str(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(clsgen.Null2Str(ex.Message.ToString()), frmname, errForm, constr, IdVal);
                Console.WriteLine(ex.Message.ToString());
                return -1;
                throw;
            }
            return 1;
        }

    }
}
