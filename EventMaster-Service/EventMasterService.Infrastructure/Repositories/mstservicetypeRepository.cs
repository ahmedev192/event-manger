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

namespace EventMasterService.Infrastructure.Repositories
{
    public class mstservicetypeRepository : ImstservicetypeRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public mstservicetypeRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public int Delete(DeleteDTO delentity)
        {
            string sqlstr = "";
            DataTable dt;
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                bool ret1 = clsgen.DeleteData("mstservicetype", "id", Convert.ToString(delentity.id), delentity.delby, constr);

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

        public mstservicetypeDTO GetById(Guid Id)
        {
            mstservicetypeDTO model = new mstservicetypeDTO();
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                sqlstr = "select * from mstservicetype where id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "mstservicetype", constr);
                if (dt.Rows.Count > 0)
                {
                    model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["id"]));
                    model.code = clsgen.Null2lng(dt.Rows[0]["code"]);
                    model.servicetype = clsgen.Null2Str(dt.Rows[0]["servicetype"]);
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

        public IEnumerable<mstservicetypelist> GetAllList()
        {
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                List<mstservicetypelist> mstservicetypedto = new List<mstservicetypelist>();

                sqlstr = "";
                sqlstr = "select * from mstservicetypelist order by servicetype ";
                dt = clsgen.FillDataTable(sqlstr, "mstservicetype", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        mstservicetypelist model = new mstservicetypelist();

                        model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        model.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        model.servicetype = clsgen.Null2Str(dt.Rows[cnt]["servicetype"]);

                        mstservicetypedto.Add(model);
                    }
                }

                return mstservicetypedto;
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

        public int SaveData(mstservicetypeDTO entity)
        {
            int output = 0;
            string sqlstr = "";
            DataTable dt, dt1;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                if (entity.id == Guid.Empty)
                {

                    int count = _Context.mstservicetype.Where(c => c.servicetype == entity.servicetype.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {

                        long code = clsgen.GetMaxValueId("mstservicetype", "code", constr);

                        var state = new mstservicetype()
                        {
                            id = Guid.NewGuid(),
                            code = clsgen.Null2lng(code),
                            servicetype = entity.servicetype,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };

                        _Context.Add(state);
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
                    int count = _Context.mstservicetype.Where(c => c.servicetype == entity.servicetype.Trim() && c.id != entity.id).Count();
                    if (count == 0)
                    {

                        sqlstr = " update mstservicetype set servicetype ='" + entity.servicetype + "' , id ='" + entity.id + "' ,  " +
                                            " updatedby ='" + entity.updatedby + "', updateddatetime ='" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                            " where id ='" + entity.id + "' ";
                        clsgen.ExecuteMsSqlCommand(sqlstr, constr);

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
