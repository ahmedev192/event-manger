using AutoMapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using EventMasterService.Application.Interfaces;
using EventMasterService.Infrastructure.Entity;
using EventMasterService.Infrastructure.Helpers;
using EventMasterService.Core.DTOS;
using EventMasterService.core.DTOS;
using EventMasterService.Core.Entities;
using System.Data;

namespace EventMasterService.Infrastructure.Repositories
{
    public class UserMasterRepository : IUserMasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public UserMasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("usermaster", "userid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public usermasterDTO GetById(Guid Id)
        {
            GeneralEntity clsgen = new GeneralEntity();
            usermasterDTO model = new usermasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";

            try
            {
                sqlstr = "";
                sqlstr = " select *  from usermaster where userid = '" + Id + "' ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "usr", constr);
                if (dt.Rows.Count > 0)
                {
                    model.userid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["userid"]));
                    model.username = clsgen.Null2Str(dt.Rows[0]["username"]);
                    model.userpwd = clsgen.Null2Str(dt.Rows[0]["userpwd"]);
                    model.usermobile = clsgen.Null2lng(dt.Rows[0]["usermobile"]);
                    model.useremail = clsgen.Null2Str(dt.Rows[0]["useremail"]);
                    model.userstatus = clsgen.Null2Str(dt.Rows[0]["userstatus"]);
                    model.groupid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["groupid"]));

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

        public IEnumerable<usermasterDTO> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<usermasterDTO> data = new List<usermasterDTO>();

                string sqlstr = "";
                sqlstr = " select * from usermasterlist order by username ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "user", constr);

                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        usermasterDTO obj = new usermasterDTO();

                        obj.userid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["userid"]));
                        obj.username = clsgen.Null2Str(dt.Rows[cnt]["username"]);
                        obj.usergroupname = clsgen.Null2Str(dt.Rows[cnt]["groupname"]);
                        obj.useremail = clsgen.Null2Str(dt.Rows[cnt]["useremail"]);
                        obj.usermobile = clsgen.Null2lng(dt.Rows[cnt]["usermobile"]);
                        obj.userstatus = clsgen.Null2Str(dt.Rows[cnt]["userstatus"]);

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

        public int SaveData(usermasterDTO entity)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";

            try
            {
                Double pid = 0;

                if (entity.userid == Guid.Empty)
                {

                    int count = _Context.usermaster.Where(c => c.username == entity.username).Count();
                    if (count == 0)
                    {
                     
                        sqlstr = "";
                        sqlstr = " insert into usermaster (userid,username,userpwd,usermobile,useremail,userstatus,groupid,syncflg,delflg) values ( " +
                                    " '" + Guid.NewGuid() + "','" + entity.username + "','" + EncryptDecrypt.Encrypt(entity.userpwd) + "','" + entity.usermobile + "','" + entity.useremail + "','" + entity.userstatus + "', " +
                                    "  '" + entity.groupid + "',  '0', '0') ";
                        clsgen.ExecuteMsSqlCommand(sqlstr, constr);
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
                    sqlstr = " update usermaster set  " +
                        " username= '" + clsgen.Null2Str(entity.username) + "', " +
                        " usermobile = '" + clsgen.Null2lng(entity.usermobile) + "', " +
                        " useremail = '" + clsgen.Null2Str(entity.useremail) + "', " +
                        " userstatus = '" + clsgen.Null2Str(entity.userstatus) + "', " +
                        " groupid = '" + Convert.ToDouble(entity.groupid) + "', " +
                        " where userid = '" + entity.userid + "' ";
                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);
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

        public int ChangePassword(string userid, string newpass)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            try
            {

                sqlstr = "";
                sqlstr = " update usermaster set userpwd = '" + EncryptDecrypt.Encrypt(newpass) + "' where userid = '" + userid + "'";
                clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                output = 1;
                return output;
            }
            catch (Exception ex)
            {

                output = 0;
                throw;
            }
            return output;
        }

        public IEnumerable<userlog> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            GeneralEntity clsgen = new GeneralEntity();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            DataTable dt;

            try
            {
                List<userlog> data = new List<userlog>();


                sqlstr = "";
                sqlstr = " select username,groupname,logindate,logindatetime,logoutdatetime,machinename,userstatus" +
                                " from userlog " +
                                " inner join usermasterlist on (userlog.userid=usermasterlist.userid) " +
                                " where logindate >='" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and logindate <='" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "' " +
                                " order by logindatetime desc ";
                dt = clsgen.FillDataTable(sqlstr, "bill", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        userlog obj = new userlog();

                        obj.username = clsgen.Null2Str(dt.Rows[cnt]["username"]);
                        obj.usergroup = clsgen.Null2Str(dt.Rows[cnt]["groupname"]);
                        obj.machinename = clsgen.Null2Str(dt.Rows[cnt]["machinename"]);

                        obj.logindate = Convert.ToDateTime(dt.Rows[cnt]["logindate"]).ToString("dd/MM/yyyy");

                        if (String.IsNullOrEmpty(clsgen.Null2Str(dt.Rows[cnt]["logindatetime"])))
                        {
                            obj.logintime = "";
                        }
                        else
                        {
                            obj.logintime = Convert.ToDateTime(dt.Rows[cnt]["logindatetime"]).ToString("dd/MM/yyyy HH:mm:ss");
                        }

                        if (String.IsNullOrEmpty(clsgen.Null2Str(dt.Rows[cnt]["logoutdatetime"])))
                        {
                            obj.logoutdate = "";
                        }
                        else
                        {
                            obj.logoutdate = Convert.ToDateTime(dt.Rows[cnt]["logoutdatetime"]).ToString("dd/MM/yyyy HH:mm:ss");
                        }

                        obj.userstatus = clsgen.Null2Str(dt.Rows[cnt]["userstatus"]);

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

    }
}
