using AutoMapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using EventMasterService.Application.Interfaces;
using EventMasterService.Infrastructure.Entity;
using EventMasterService.Core.DTOS;
using EventMasterService.core.DTOS;
using System.Data;

namespace EventMasterService.Infrastructure.Repositories
{
    public class UserInfoRepository : IUserInfoRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;
        public UserInfoRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
        {
            _configuration = configuration;
            _Context = Context;
            _mapper = mapper;
        }

        public userinfoDTO GetById(Double Id)
        {
            GeneralEntity clsgen = new GeneralEntity();
            userinfoDTO model = new userinfoDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");
            string sqlstr = "";
            DataTable dt;
            try
            {
                sqlstr = "";
                sqlstr = " select * from userinfo  ";
                dt = clsgen.FillDataTable(sqlstr, "usr", constr);
                if (dt.Rows.Count > 0)
                {
                    model.infoid = clsgen.Null2lng(dt.Rows[0]["infoid"]);
                    model.compcode = clsgen.Null2Str(dt.Rows[0]["compcode"]);
                    model.compname = clsgen.Null2Str(dt.Rows[0]["compname"]);
                    model.compaddr = clsgen.Null2Str(dt.Rows[0]["compaddr"]);
                    model.compcity = clsgen.Null2Str(dt.Rows[0]["compcity"]);
                    model.compzip = clsgen.Null2lng(dt.Rows[0]["compzip"]);
                    model.compstate = clsgen.Null2Str(dt.Rows[0]["compstate"]);
                    model.compcontry = clsgen.Null2Str(dt.Rows[0]["compcontry"]);
                    model.compphone = clsgen.Null2Str(dt.Rows[0]["compphone"]);
                    model.compmobile1 = clsgen.Null2lng(dt.Rows[0]["compmobile1"]);
                    model.compmobile2 = clsgen.Null2lng(dt.Rows[0]["compmobile2"]);
                    model.compemail = clsgen.Null2Str(dt.Rows[0]["compemail"]);
                    model.compweb = clsgen.Null2Str(dt.Rows[0]["compweb"]);
                    model.compgstno = clsgen.Null2Str(dt.Rows[0]["compgstno"]);
                    model.comppanno = clsgen.Null2Str(dt.Rows[0]["comppanno"]);
                    
                    model.footerimage = clsgen.Null2Str(dt.Rows[0]["footerimage"]);
                    model.headerimage= clsgen.Null2Str(dt.Rows[0]["headerimage"]);
                }
                else
                {
                    model.infoid = 0;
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

        public IEnumerable<userinfoDTO> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();

            try
            {

                List<userinfoDTO> data = new List<userinfoDTO>();

                string sqlstr = "";
                sqlstr = " select * from userinfo  ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "user", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        userinfoDTO obj = new userinfoDTO();

                        obj.infoid = Convert.ToInt64(dt.Rows[cnt]["infoid"]);
                        obj.compcode = clsgen.Null2Str(dt.Rows[cnt]["compcode"]);
                        obj.compname = clsgen.Null2Str(dt.Rows[cnt]["compname"]);
                        obj.compcity = clsgen.Null2Str(dt.Rows[cnt]["compcity"]);
                        obj.compstate = clsgen.Null2Str(dt.Rows[cnt]["compstate"]);
                        obj.compphone = clsgen.Null2Str(dt.Rows[cnt]["compphone"]);
                        obj.compmobile1 = clsgen.Null2lng(dt.Rows[cnt]["compmobile1"]);
                        obj.compemail = clsgen.Null2Str(dt.Rows[cnt]["compemail"]);
                        obj.compweb = clsgen.Null2Str(dt.Rows[cnt]["compweb"]);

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

        public int SaveData(userinfoDTO entity)
        {
            int output = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";

            try
            {
                Double pid = 0;
                if (entity.infoid == 0)
                {

                    long tblid1 = 0;
                    long codes = 0;

                    tblid1 = clsgen.GetMaxValueId("userinfo", "infoid", constr);
                    codes = tblid1;

                    sqlstr = "";
                    sqlstr = " insert into userinfo (infoid,compcode,compname,compaddr,compzip,compstate,compcontry,compphone,compmobile1,compmobile2,compemail,compweb,compgstno, " +
                                " comppanno,compcity  ) values ( " +
                                "  '" + clsgen.Null2Str(tblid1) + "',  '" + clsgen.Null2Str(entity.compcode) + "', '" + clsgen.Null2Str(entity.compname) + "', '" + clsgen.Null2Str(entity.compaddr) + "',  " +
                                " '" + clsgen.Null2lng(entity.compzip) + "', '" + clsgen.Null2Str(entity.compstate) + "', '" + clsgen.Null2Str(entity.compcontry) + "', " +
                                " '" + clsgen.Null2Str(entity.compphone) + "', '" + clsgen.Null2lng(entity.compmobile1) + "', '" + clsgen.Null2lng(entity.compmobile2) + "', '" + clsgen.Null2Str(entity.compemail) + "', '" + clsgen.Null2Str(entity.compweb) + "', " +
                                " '" + clsgen.Null2Str(entity.compgstno) + "', '" + clsgen.Null2Str(entity.comppanno) + "',  " +
                                "  '" + clsgen.Null2Str(entity.compcity) + "' ) ";

                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);
                    output = 1;
                }
                else
                {
                    sqlstr = "";
                    sqlstr = " update userinfo set " +
                                " compcode= '" + clsgen.Null2Str(entity.compcode) + "', " +
                                " compname = '" + clsgen.Null2Str(entity.compname) + "',  " +
                                " compaddr = '" + clsgen.Null2Str(entity.compaddr) + "', " +
                                " compcity = '" + clsgen.Null2Str(entity.compcity) + "',  " +
                                " compzip = '" + clsgen.Null2lng(entity.compzip) + "', " +
                                " compstate = '" + clsgen.Null2Str(entity.compstate) + "', " +
                                " compcontry = '" + clsgen.Null2Str(entity.compcontry) + "', " +
                                " compphone = '" + clsgen.Null2Str(entity.compphone) + "', " +
                                " compmobile1 = '" + clsgen.Null2lng(entity.compmobile1) + "', " +
                                " compmobile2 = '" + clsgen.Null2lng(entity.compmobile2) + "', " +
                                " compemail = '" + clsgen.Null2Str(entity.compemail) + "', " +
                                " compweb = '" + clsgen.Null2Str(entity.compweb) + "', " +
                                " compgstno = '" + clsgen.Null2Str(entity.compgstno) + "', " +
                                " comppanno = '" + clsgen.Null2Str(entity.comppanno) + "'  " +
                                " where infoid = '" + entity.infoid + "' ";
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

    }
}
