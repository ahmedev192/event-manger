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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EventMasterService.Infrastructure.Repositories
{
    public class UserGroupRightsRepository : IUserGroupRightsRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public UserGroupRightsRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public IEnumerable<usergrouprightsDTO> GetById(Guid Id)
        {
            List<usergrouprightsDTO> model = new List<usergrouprightsDTO>();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {

                sqlstr = "";
                sqlstr = " select urightsid, usergrouprights.groupid, usergroupmaster.groupname, usergrouprights.rightsid, rights.rightsname, rights.modulename, " +
                            " addrights, editrights, deleterights, printrights, viewrights, exportrights " +
                            " from usergrouprights " +
                            " inner join usergroupmaster on (usergrouprights.groupid=usergroupmaster.groupid) " +
                            " left join rights on (usergrouprights.rightsid=rights.rightsid ) " +
                            " where usergrouprights.groupid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "group", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        usergrouprightsDTO obj = new usergrouprightsDTO();

                        obj.urightsid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["urightsid"]));
                        obj.groupid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["groupid"]));
                        obj.groupname = clsgen.Null2Str(dt.Rows[cnt]["groupname"]);
                        obj.rightsid = clsgen.Null2lng (dt.Rows[cnt]["rightsid"]);
                        obj.rightsname = clsgen.Null2Str(dt.Rows[cnt]["rightsname"]);
                        obj.modulename = clsgen.Null2Str(dt.Rows[cnt]["modulename"]) ;

                        obj.addrights = Convert.ToBoolean(dt.Rows[cnt]["addrights"]);
                        obj.editrights = Convert.ToBoolean(dt.Rows[cnt]["editrights"]);
                        obj.deleterights = Convert.ToBoolean(dt.Rows[cnt]["deleterights"]);
                        obj.printrights = Convert.ToBoolean(dt.Rows[cnt]["printrights"]);
                        obj.viewrights = Convert.ToBoolean(dt.Rows[cnt]["viewrights"]);
                        obj.exportrights = Convert.ToBoolean(dt.Rows[cnt]["exportrights"]);

                        model.Add(obj);
                    }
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

        public IEnumerable<rightsDTO> GetAllFormsList()
        {
            List<rightsDTO> model = new List<rightsDTO>();

            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            GeneralEntity clsgen = new GeneralEntity();
            DataTable dt;

            try
            {
                sqlstr = "";
                sqlstr = " select * from rights  ";
                dt = clsgen.FillDataTable(sqlstr, "group", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        rightsDTO obj = new rightsDTO();

                        obj.rightsid = clsgen.Null2lng(dt.Rows[cnt]["rightsid"]);
                        obj.rightsname = clsgen.Null2Str(dt.Rows[cnt]["rightsname"]);
                        obj.modulename = clsgen.Null2Str(dt.Rows[cnt]["modulename"]) ;

                        model.Add(obj);
                    }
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
        }

        public int SaveData(List<usergrouprightsDTO> entity)
        {
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            try
            {

                foreach (var entity1 in entity)
                {
                    if (entity1.urightsid == Guid.Empty)
                    {
                        if (entity1.rightsid != 0)
                        {


                            var user_rights = new usergrouprights()
                            {
                                urightsid = Guid.NewGuid(),
                                groupid = entity1.groupid,
                                rightsid = entity1.rightsid,
                                addrights = entity1.addrights,
                                editrights = entity1.editrights,
                                deleterights = entity1.deleterights,
                                printrights = entity1.printrights,
                                exportrights = entity1.exportrights,
                                viewrights = entity1.viewrights,
                                addedby = entity1.addedby,
                                addeddate = DateTime.Now,
                                delflg = false,
                            };
                            _Context.Add(user_rights);
                            _Context.SaveChanges();
                        }
                        else
                        {
                            var forms = _Context.rights.Where(c => c.rightsname == entity1.rightsname.Trim()).FirstOrDefault();
                            if (forms != null)
                            {

                                Double formsid1 = forms.rightsid;
                                var user_rights = new usergrouprights()
                                {
                                    urightsid = Guid.NewGuid(),
                                    groupid = entity1.groupid,
                                    rightsid = entity1.rightsid,
                                    addrights = entity1.addrights,
                                    editrights = entity1.editrights,
                                    deleterights = entity1.deleterights,
                                    printrights = entity1.printrights,
                                    exportrights = entity1.exportrights,
                                    viewrights = entity1.viewrights,
                                    addedby = entity1.addedby,
                                    addeddate = DateTime.Now,
                                    delflg = false,
                                };
                                _Context.Add(user_rights);
                                _Context.SaveChanges();
                            }
                        }
                    }
                    else
                    {
                        if (entity1.urightsid != Guid.Empty)
                        {
                            var user_rights = _Context.usergrouprights.Where(c => c.urightsid == entity1.urightsid).FirstOrDefault();

                            user_rights.groupid = entity1.groupid;
                            user_rights.rightsid = entity1.rightsid;
                            user_rights.addrights = entity1.addrights;
                            user_rights.editrights = entity1.editrights;
                            user_rights.deleterights = entity1.deleterights;
                            user_rights.printrights = entity1.printrights;
                            user_rights.exportrights = entity1.exportrights;
                            user_rights.viewrights = entity1.viewrights;
                            user_rights.updatedby = entity1.updatedby;
                            user_rights.updateddatetime = DateTime.Now;
                            _Context.SaveChanges();
                        }
                    }
                }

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
                Console.WriteLine(ex.Message.ToString());
                return -1;
                throw;
            }
            return output;
        }

    }
}
