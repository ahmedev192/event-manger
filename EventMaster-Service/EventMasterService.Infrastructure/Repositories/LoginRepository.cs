using EventMasterService.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using EventMasterService.Infrastructure.Entity;
using System.Linq;
using System.Data;
using EventMasterService.Core.Entities;
using EventMasterService.Infrastructure.Helpers;

namespace EventMasterService.Infrastructure.Repositories
{
    /// <summary>
	/// This Class is the Login Service Repository
	/// </summary>
	/// <RevisionHistory>Created By Devanshi On 25-Dec-2021</RevisionHistory>	
    public class LoginRepository : ILoginRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        public LoginRepository(IConfiguration configuration, DBContext Context)
        {
            _configuration = configuration;
            _Context = Context;
        }

        public LoginModel GetLoginDetails(AdminLoginModel login)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                LoginModel loginm = new LoginModel();

                string sqlstr = "";
                sqlstr = " select * from usermaster where useremail='" + login.EmailID + "' and userpwd='" + EncryptDecrypt.Encrypt(login.Password) + "' and userstatus='Active' ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "user", constr);

                if (dt.Rows.Count > 0)
                {
                    loginm.LoginId = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["userid"]));
                    loginm.UserId = clsgen.Null2Str(dt.Rows[0]["username"]);
                    loginm.Name = clsgen.Null2Str(dt.Rows[0]["username"]);
                    loginm.RoleId = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["groupid"]));

                    loginm.compname = "";
                sqlstr = "";
                    sqlstr = " select infoid, compname from userinfo ";
                    DataTable dt1 = clsgen.FillDataTable(sqlstr, "user", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        loginm.compname = clsgen.Null2Str(dt1.Rows[0]["compname"]);
                    }
                }

                return loginm;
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

