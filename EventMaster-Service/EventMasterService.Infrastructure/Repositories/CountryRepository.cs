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
    public class CountryRepository : ICountryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public CountryRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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

                bool ret1 = clsgen.DeleteData("countrymaster", "countryid", Convert.ToString(delentity.id), delentity.delby, constr);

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

        public countrymasterDTO GetById(Guid Id)
        {
            countrymasterDTO model = new countrymasterDTO();
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                sqlstr = "select * from countrymaster where countryid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "country", constr);
                if (dt.Rows.Count > 0)
                {
                    model.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["countryid"]));
                    model.countrycode = clsgen.Null2Str(dt.Rows[0]["countrycode"]);
                    model.countryname = clsgen.Null2Str(dt.Rows[0]["countryname"]);
                    model.recstatus = clsgen.Null2Str(dt.Rows[0]["recstatus"]);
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

        public IEnumerable<countrymasterlist> GetAllList()
        {
            string sqlstr = "";
            DataTable dt;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                List<countrymasterlist> countrydto = new List<countrymasterlist>();

                sqlstr = "";
                sqlstr = "select * from countrymasterlist order by countryname ";
                dt = clsgen.FillDataTable(sqlstr, "country", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        countrymasterlist model = new countrymasterlist();

                        model.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["countryid"]));
                        model.countrycode = clsgen.Null2Str(dt.Rows[cnt]["countrycode"]);
                        model.countryname = clsgen.Null2Str(dt.Rows[cnt]["countryname"]);
                        model.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        countrydto.Add(model);
                    }
                }

                return countrydto;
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

        public int SaveData(countrymasterDTO entity)
        {
            int output = 0;
            string sqlstr = "";
            DataTable dt, dt1;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                if (entity.countryid == Guid.Empty)
                {
                    int count = _Context.countrymaster.Where(c => c.countryname == entity.countryname.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {

                        var state = new countrymaster()
                        {
                            countryid = Guid.NewGuid(),
                            countrycode = clsgen.Null2Str(entity.countrycode),
                            countryname = entity.countryname.Trim(),
                            recstatus = entity.recstatus,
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
                    int count = _Context.countrymaster.Where(c => c.countryname == entity.countryname.Trim() && c.countryid != entity.countryid).Count();
                    if (count == 0)
                    {

                        sqlstr = " update countrymaster set countryname ='" + entity.countryname + "' , countryid ='" + entity.countryid + "' , recstatus = '" + entity.recstatus + "', " +
                                            " updatedby ='" + entity.updatedby + "', updateddatetime ='" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                            " where countryid ='" + entity.countryid + "' ";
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
