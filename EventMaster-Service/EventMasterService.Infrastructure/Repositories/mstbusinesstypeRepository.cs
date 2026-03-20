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
    public class mstbusinesstypeRepository : ImstbusinesstypeRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public mstbusinesstypeRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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

                bool ret1 = clsgen.DeleteData("mstbusinesstype", "id", Convert.ToString(delentity.id), delentity.delby, constr);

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

        public mstbusinesstypeDTO GetById(Guid Id)
        {
            mstbusinesstypeDTO model = new mstbusinesstypeDTO();
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                sqlstr = "select * from mstbusinesstype where id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "mstbusinesstype", constr);
                if (dt.Rows.Count > 0)
                {
                    model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["id"]));
                    model.code = clsgen.Null2lng(dt.Rows[0]["code"]);
                    model.businesstype = clsgen.Null2Str(dt.Rows[0]["businesstype"]);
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

        public IEnumerable<mstbusinesstypelist> GetAllList()
        {
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                List<mstbusinesstypelist> mstbusinesstypedto = new List<mstbusinesstypelist>();

                sqlstr = "";
                sqlstr = "select * from mstbusinesstypelist order by businesstype ";
                dt = clsgen.FillDataTable(sqlstr, "mstbusinesstype", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        mstbusinesstypelist model = new mstbusinesstypelist();

                        model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        model.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        model.businesstype = clsgen.Null2Str(dt.Rows[cnt]["businesstype"]);

                        mstbusinesstypedto.Add(model);
                    }
                }

                return mstbusinesstypedto;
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

        public int SaveData(mstbusinesstypeDTO entity)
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

                    int count = _Context.mstbusinesstype.Where(c => c.businesstype == entity.businesstype.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {

                        long code = clsgen.GetMaxValueId("mstbusinesstype", "code", constr);

                        var state = new mstbusinesstype()
                        {
                            id = Guid.NewGuid(),
                            code = clsgen.Null2lng(code),
                            businesstype = entity.businesstype,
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
                    int count = _Context.mstbusinesstype.Where(c => c.businesstype == entity.businesstype.Trim() && c.id != entity.id).Count();
                    if (count == 0)
                    {

                        sqlstr = " update mstbusinesstype set businesstype ='" + entity.businesstype + "' , id ='" + entity.id + "' ,  " +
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
