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
    public class UserGroupRepository : IUserGroupRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public UserGroupRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("usergroupmaster", "groupid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public usergroupmasterDTO GetById(Guid Id)
        {
            usergroupmasterDTO model = new usergroupmasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                var tpa = _Context.usergroupmaster.Where(c => c.groupid == Id).FirstOrDefault();
                var tpadto = _mapper.Map<usergroupmasterDTO>(tpa);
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

        public IEnumerable<usergroupmasterDTO> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<usergroupmasterDTO> data = new List<usergroupmasterDTO>();

                sqlstr = "";
                sqlstr = " select * from usergroupmasterlist order by groupname ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "grp", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        usergroupmasterDTO obj = new usergroupmasterDTO();

                        obj.groupid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["groupid"]));
                        obj.groupno = clsgen.Null2lng(dt.Rows[cnt]["groupno"]);
                        obj.groupname = Convert.ToString(dt.Rows[cnt]["groupname"]);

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

        public int SaveData(usergroupmasterDTO entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                string pid = "";


                if (entity.groupid == Guid.Empty)
                {

                    int count = _Context.usergroupmaster.Where(c => c.groupname == entity.groupname).Count();
                    if (count == 0)
                    {
                        long codes = clsgen.GetMaxValueId("usergroupmaster", "groupno", constr);

                        var tpa = new usergroupmaster()
                        {
                            groupid = Guid.NewGuid(),
                            groupno = codes,
                            groupname = entity.groupname,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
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
                    int count = _Context.usergroupmaster.Where(c => c.groupname == entity.groupname && c.groupid != entity.groupid).Count();
                    if (count == 0)
                    {
                        var tpa = _Context.usergroupmaster.Where(c => c.groupid == entity.groupid).FirstOrDefault();
                        tpa.groupname = entity.groupname;
                        tpa.updatedby = entity.updatedby;
                        tpa.updateddatetime = DateTime.Now;
                        tpa.delflg = false;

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
