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
    public class CityRepository : ICityRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public CityRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("citymaster", "cityid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public citymasterDTO GetById(Guid Id)
        {
            citymasterDTO model = new citymasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                citymasterDTO citydto = new citymasterDTO();

                sqlstr = "";
                sqlstr = " select cityid, citycode, cityname, statemaster.stateid, statemaster.statename, countrymaster.countryid, countrymaster.countryname, citymaster.recstatus " +
                                " from citymaster " +
                                " inner join statemaster on (statemaster.stateid=citymaster.stateid) " +
                                " inner join countrymaster on (countrymaster.countryid=citymaster.countryid) " +
                                "  where isnull(citymaster.delflg,0) = 0 and citymaster.cityid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "city", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        citydto.cityid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["cityid"]));
                        citydto.citycode = clsgen.Null2Str(dt.Rows[cnt]["citycode"]);
                        citydto.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        citydto.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        citydto.countryname = clsgen.Null2Str(dt.Rows[cnt]["countryname"]);
                        citydto.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        citydto.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stateid"]));
                        citydto.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["countryid"]));

                    }
                }

                return citydto;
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

        public IEnumerable<citymasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<citymasterlist> citydto = new List<citymasterlist>();

                sqlstr = "";
                sqlstr = " select cityid, citycode, cityname, statemaster.stateid, statemaster.statename, countrymaster.countryid, countrymaster.countryname, citymaster.recstatus  " +
                                " from citymaster " +
                                " inner join statemaster on (statemaster.stateid=citymaster.stateid) " +
                                " inner join countrymaster on (countrymaster.countryid=citymaster.countryid) " +
                                "  where isnull(citymaster.delflg,0) = 0 ";
                dt = clsgen.FillDataTable(sqlstr, "city", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        citymasterlist data = new citymasterlist();

                        data.cityid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["cityid"]));
                        data.citycode = clsgen.Null2Str(dt.Rows[cnt]["citycode"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.countryname = clsgen.Null2Str(dt.Rows[cnt]["countryname"]);
                        data.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        citydto.Add(data);

                    }
                }

                return citydto;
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

        public int SaveData(citymasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.cityid == Guid.Empty)
                {
                    int count = _Context.citymaster.Where(c => c.cityname == entity.cityname.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var city = new citymaster()
                        {
                            cityid = Guid.NewGuid(),
                            citycode = entity.citycode,
                            cityname = entity.cityname.Trim(),
                            stateid = entity.stateid,
                            countryid = entity.countryid,
                            recstatus = entity.recstatus,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };
                        _Context.Add(city);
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
                    int count = _Context.citymaster.Where(c => c.cityname == entity.cityname.Trim() && c.cityid != entity.cityid).Count();
                    if (count == 0)
                    {
                        var city = _Context.citymaster.Where(c => c.cityid == entity.cityid).FirstOrDefault();
                        city.cityname = entity.cityname.Trim();
                        city.citycode = entity.citycode;
                        city.stateid = entity.stateid;
                        city.countryid = entity.countryid;
                        city.recstatus = entity.recstatus;
                        city.updatedby = entity.updatedby;
                        city.updateddatetime = DateTime.Now;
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
