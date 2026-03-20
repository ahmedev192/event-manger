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
    public class sectionmasterRepository : IsectionmasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public sectionmasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("sectionmaster", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public sectionmasterDTO GetById(Guid Id)
        {
            sectionmasterDTO model = new sectionmasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                sqlstr = "";
                sqlstr = " select * from sectionmaster where id = '" + Id + "' ";
                 dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {

                    model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["id"]));
                    model.code = clsgen.Null2lng(dt.Rows[0]["code"]);
                    model.sectionname = Convert.ToString(dt.Rows[0]["sectionname"]);

                    model.rawspacerate = clsgen.Null2Float(dt.Rows[0]["rawspacerate"]);
                    model.shellspacerate = clsgen.Null2Float(dt.Rows[0]["shellspacerate"]);
                    model.packagespacerate = clsgen.Null2Float(dt.Rows[0]["packagespacerate"]);

                }

                return model;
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

        public IEnumerable<sectionmasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<sectionmasterlist> data = new List<sectionmasterlist>();

                sqlstr = "";
                sqlstr = " select * from sectionmasterlist order by sectionname ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        sectionmasterlist obj = new sectionmasterlist();

                        obj.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        obj.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        obj.sectionname = Convert.ToString(dt.Rows[cnt]["sectionname"]);

                        obj.rawspacerate =float.Parse( clsgen.Null2Str(dt.Rows[cnt]["rawspacerate"]));
                        obj.shellspacerate =  float.Parse(clsgen.Null2Str(dt.Rows[cnt]["shellspacerate"]));
                        obj.packagespacerate = float.Parse(clsgen.Null2Str(dt.Rows[cnt]["packagespacerate"]));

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

        public int SaveData(sectionmasterDTO entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            try
            {
                string pid = "";


                if (entity.id == Guid.Empty)
                {

                    int count = _Context.sectionmaster.Where(c => c.sectionname == entity.sectionname).Count();
                    if (count == 0)
                    {
                        long codes = clsgen.GetMaxValueId("sectionmaster", "code", constr);

                        var tpa = new sectionmaster()
                        {
                            id = Guid.NewGuid(),
                            code = codes,
                            sectionname = entity.sectionname,
                            rawspacerate = entity.rawspacerate,
                            shellspacerate = entity.shellspacerate,
                            packagespacerate = entity.packagespacerate,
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


                    sqlstr = "";
                    sqlstr = " update sectionmaster set sectionname ='" + clsgen.Null2Str(entity.sectionname) + "', rawspacerate = '" + entity.rawspacerate + "',shellspacerate = '" +entity.shellspacerate + "', " +
                                " packagespacerate = '" +entity.packagespacerate + "', " +
                                " updatedby = '" + entity.updatedby + "', updateddatetime = '" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                " where id ='" + entity.id + "' ";
                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);
                    output = 1;

                    //int count = _Context.sectionmaster.Where(c => c.sectionname == entity.sectionname && c.id != entity.id).Count();
                    //if (count == 0)
                    //{
                    //    var tpa = _Context.sectionmaster.Where(c => c.id == entity.id).FirstOrDefault();
                    //    tpa.sectionname = entity.sectionname;
                    //    tpa.rawspacerate = entity.rawspacerate;
                    //    tpa.shellspacerate = entity.shellspacerate;
                    //    tpa.packagespacerate = entity.packagespacerate;
                    //    tpa.updatedby = entity.updatedby;
                    //    tpa.updateddatetime = DateTime.Now;
                    //    tpa.delflg = false;
                    //    tpa.syncflg = 1;

                    //    _Context.SaveChanges();
                    //    output = 1;
                    //}
                    //else
                    //{
                    //    output = 2;
                    //}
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
