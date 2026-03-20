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
    public class mstbusinesscategoryRepository : ImstbusinesscategoryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public mstbusinesscategoryRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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

                bool ret1 = clsgen.DeleteData("mstbusinesscategory", "id", Convert.ToString(delentity.id), delentity.delby, constr);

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

        public mstbusinesscategoryDTO GetById(Guid Id)
        {
            mstbusinesscategoryDTO model = new mstbusinesscategoryDTO();
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                sqlstr = "select * from mstbusinesscategory where id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "mstbusinesscategory", constr);
                if (dt.Rows.Count > 0)
                {
                    model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["id"]));
                    model.code = clsgen.Null2lng(dt.Rows[0]["code"]);
                    model.businesscategory = clsgen.Null2Str(dt.Rows[0]["businesscategory"]);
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

        public IEnumerable<mstbusinesscategorylist> GetAllList()
        {
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                List<mstbusinesscategorylist> mstbusinesscategorydto = new List<mstbusinesscategorylist>();

                sqlstr = "";
                sqlstr = "select * from mstbusinesscategorylist order by businesscategory ";
                dt = clsgen.FillDataTable(sqlstr, "mstbusinesscategory", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        mstbusinesscategorylist model = new mstbusinesscategorylist();

                        model.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        model.code = clsgen.Null2lng(dt.Rows[cnt]["code"]);
                        model.businesscategory = clsgen.Null2Str(dt.Rows[cnt]["businesscategory"]);

                        mstbusinesscategorydto.Add(model);
                    }
                }

                return mstbusinesscategorydto;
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

        public int SaveData(mstbusinesscategoryDTO entity)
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

                    int count = _Context.mstbusinesscategory.Where(c => c.businesscategory == entity.businesscategory.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {

                        long code = clsgen.GetMaxValueId("mstbusinesscategory", "code", constr);

                        var state = new mstbusinesscategory()
                        {
                            id = Guid.NewGuid(),
                            code = clsgen.Null2lng(code),
                            businesscategory = entity.businesscategory,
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
                    int count = _Context.mstbusinesscategory.Where(c => c.businesscategory == entity.businesscategory.Trim() && c.id != entity.id).Count();
                    if (count == 0)
                    {

                        sqlstr = " update mstbusinesscategory set businesscategory ='" + entity.businesscategory + "' , id ='" + entity.id + "' ,  " +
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
