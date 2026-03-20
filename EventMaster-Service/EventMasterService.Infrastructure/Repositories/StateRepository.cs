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
    public class StateRepository : IStateRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public StateRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public int Delete(DeleteDTO delentity)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                bool ret1 = clsgen.DeleteData("statemaster", "stateid", Convert.ToString(delentity.id), delentity.delby, constr);

                if (ret1 == false)
                {
                    output = 0;
                }
                else
                {
                    output = 1;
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

        public statemasterDTO GetById(Guid Id)
        {
            statemasterDTO model = new statemasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {

                sqlstr = "select statemaster.stateid, statemaster.statecode, statemaster.statename, statemaster.recstatus, countrymaster.countryid, countrymaster.countryname " +
                                " from statemaster " +
                                " inner join countrymaster on (statemaster.countryid=countrymaster.countryid) " +
                                " where stateid='" + Id + "' ";

                dt = clsgen.FillDataTable(sqlstr, "country", constr);
                if (dt.Rows.Count > 0)
                {
                    model.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["stateid"]));
                    model.statecode = clsgen.Null2Str(dt.Rows[0]["statecode"]);
                    model.statename = clsgen.Null2Str(dt.Rows[0]["statename"]);
                    model.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["countryid"]));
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

        public IEnumerable<statemasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {

                List<statemasterlist> statedto = new List<statemasterlist>();

                sqlstr = "select statemaster.stateid, statemaster.statecode, statemaster.statename, statemaster.recstatus, countrymaster.countryid, countrymaster.countryname " +
                                " from statemaster " +
                                " inner join countrymaster on (statemaster.countryid=countrymaster.countryid) " +
                                " where isnull(statemaster.delflg, 0) = 0 " +
                                " order by statename ";

                dt = clsgen.FillDataTable(sqlstr, "country", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        statemasterlist model = new statemasterlist();

                        model.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stateid"]));
                        model.statecode = clsgen.Null2Str(dt.Rows[cnt]["statecode"]);
                        model.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        model.countryname = clsgen.Null2Str(dt.Rows[cnt]["countryname"]);
                        model.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        statedto.Add(model);
                    }
                }

                return statedto;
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

        public IEnumerable<statemasterDTO> GetStateList(Guid countryid)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<statemasterDTO> statedto = new List<statemasterDTO>();

                sqlstr = "select statemaster.stateid, statemaster.statecode, statemaster.statename, statemaster.recstatus, countrymaster.countryid, countrymaster.countryname " +
                                " from statemaster " +
                                " inner join countrymaster on (statemaster.countryid=countrymaster.countryid) " +
                                " where statemaster.countryid = '" + countryid + "' and isnull(statemaster.delflg, 0) = 0 " +
                                " order by statename ";

                dt = clsgen.FillDataTable(sqlstr, "country", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        statemasterDTO model = new statemasterDTO();

                        model.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stateid"]));
                        model.statecode = clsgen.Null2Str(dt.Rows[cnt]["statecode"]);
                        model.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        model.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["countryid"]));
                        model.countryname = clsgen.Null2Str(dt.Rows[cnt]["countryname"]);
                        model.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        statedto.Add(model);
                    }
                }

                return statedto;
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

        public int SaveData(statemasterDTO entity)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {
                Double pid = 0;
                if (entity.stateid == Guid.Empty)
                {
                    int count = _Context.statemaster.Where(c => c.statename == entity.statename.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {

                        var state = new statemaster()
                        {
                            stateid = Guid.NewGuid(),
                            statecode = entity.statecode,
                            statename = entity.statename,
                            countryid = entity.countryid,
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
                    int count = _Context.statemaster.Where(c => c.statename == entity.statename.Trim() && c.stateid != entity.stateid).Count();
                    if (count == 0)
                    {
                        string sqlstr = "";

                        sqlstr = " update statemaster set statename ='" + entity.statename + "' , countryid ='" + entity.countryid + "' , recstatus = '" + entity.recstatus + "', " +
                                            " updatedby ='" + entity.updatedby + "', updateddatetime ='" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                            " where stateid ='" + entity.stateid + "' ";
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
