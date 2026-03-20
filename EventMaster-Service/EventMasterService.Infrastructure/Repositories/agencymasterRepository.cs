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
    public class agencymasterRepository : IagencymasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public agencymasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("agencymaster", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public agencymasterDTO GetById(Guid Id)
        {
            agencymasterDTO model = new agencymasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                agencymasterDTO agencymasterdto = new agencymasterDTO();

                sqlstr = "";
                sqlstr = " select id, * from agencymaster " +
                                "  where isnull(agencymaster.delflg,0) = 0 and agencymaster.id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "agencymaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        agencymasterdto.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        agencymasterdto.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        agencymasterdto.agencyname = clsgen.Null2Str(dt.Rows[cnt]["agencyname"]);
                        agencymasterdto.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        agencymasterdto.address = clsgen.Null2Str(dt.Rows[cnt]["address"]);
                        agencymasterdto.townname = clsgen.Null2Str(dt.Rows[cnt]["townname"]);
                        agencymasterdto.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);

                        agencymasterdto.cityid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["cityid"]));
                        agencymasterdto.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stateid"]));
                        agencymasterdto.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["countryid"]));
                        agencymasterdto.servicetypeid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["servicetypeid"]));

                        agencymasterdto.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        agencymasterdto.contpermobile = clsgen.Null2Str(dt.Rows[cnt]["contpermobile"]);
                        agencymasterdto.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        agencymasterdto.website = clsgen.Null2Str(dt.Rows[cnt]["website"]);
                        agencymasterdto.pincode = clsgen.Null2lng(dt.Rows[cnt]["pincode"]);

                    }
                }

                return agencymasterdto;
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

        public IEnumerable<agencymasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<agencymasterlist> agencymasterdto = new List<agencymasterlist>();

                sqlstr = "";
                sqlstr = " select * from agencymasterlist ";
                dt = clsgen.FillDataTable(sqlstr, "agencymaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        agencymasterlist data = new agencymasterlist();

                        data.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        data.code = clsgen.Null2Str(dt.Rows[cnt]["code"]);
                        data.agencyname = clsgen.Null2Str(dt.Rows[cnt]["agencyname"]);
                        data.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        data.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        data.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        data.website= clsgen.Null2Str(dt.Rows[cnt]["website"]);

                        agencymasterdto.Add(data);

                    }
                }

                return agencymasterdto;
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

        public int SaveData(agencymasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                Double pid = 0;
                if (entity.id == Guid.Empty)
                {
                    int count = _Context.agencymaster.Where(c => c.agencyname == entity.agencyname & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var agencymaster = new agencymaster()
                        {
                            id = Guid.NewGuid(),
                            code = entity.code,
                            agencyname = entity.agencyname,
                            contactperson = entity.contactperson,
                            address = entity.address,
                            townname = entity.townname,
                            area = entity.area,
                            cityid= entity.cityid,
                            stateid = entity.stateid,
                            countryid = entity.countryid,
                            servicetypeid = entity.servicetypeid,
                            contpermobile = entity.contpermobile,
                            contactno = entity.contactno,
                            emailid = entity.emailid,
                            website= entity.website,
                            pincode = entity.pincode,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };
                        _Context.Add(agencymaster);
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
                    int count = _Context.agencymaster.Where(c => c.agencyname == entity.agencyname && c.id != entity.id).Count();
                    if (count == 0)
                    {
                        var agencymaster = _Context.agencymaster.Where(c => c.id == entity.id).FirstOrDefault();
                        agencymaster.agencyname = entity.agencyname;
                        agencymaster.contactperson = entity.contactperson;
                        agencymaster.address = entity.address;
                        agencymaster.townname = entity.townname;
                        agencymaster.area = entity.area;
                        agencymaster.cityid = entity.cityid;
                        agencymaster.stateid = entity.stateid;
                        agencymaster.countryid = entity.countryid;
                        agencymaster.servicetypeid = entity.servicetypeid;
                        agencymaster.contpermobile = entity.contpermobile;
                        agencymaster.contactno = entity.contactno;
                        agencymaster.website = entity.website;
                        agencymaster.emailid = entity.emailid;
                        agencymaster.pincode = entity.pincode;
                        agencymaster.updatedby = entity.updatedby;
                        agencymaster.updateddatetime = DateTime.Now;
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
