using AutoMapper;
using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Core.Entities;
using EventMasterService.Infrastructure.Entity;
using EventMasterService.Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace EventMasterService.Infrastructure.Repositories
{
    public class clientmasterRepository : IclientmasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public clientmasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("clientmaster", "clientid", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public clientmasterDTO GetById(Guid Id)
        {
            clientmasterDTO model = new clientmasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                clientmasterDTO clientmasterdto = new clientmasterDTO();

                sqlstr = "";
                sqlstr = " select * from clientmaster " +
                                "  where isnull(clientmaster.delflg,0) = 0 and clientmaster.clientid='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "clientmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        clientmasterdto.clientid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["clientid"]));
                        clientmasterdto.clientcode = clsgen.Null2lng(dt.Rows[cnt]["clientcode"]);
                        clientmasterdto.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        clientmasterdto.clientaddr = clsgen.Null2Str(dt.Rows[cnt]["clientaddr"]);
                        clientmasterdto.cityid = Guid.Parse( clsgen.Null2Str(dt.Rows[cnt]["cityid"]));
                        clientmasterdto.pincode = clsgen.Null2lng(dt.Rows[cnt]["pincode"]);
                        clientmasterdto.businesstypeid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["businesstypeid"]));
                        clientmasterdto.stateid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["stateid"]));
                        clientmasterdto.countryid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["countryid"]));
                        clientmasterdto.phoneno = clsgen.Null2Str(dt.Rows[cnt]["phoneno"]);
                        clientmasterdto.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        clientmasterdto.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        clientmasterdto.whatsappno = clsgen.Null2Str(dt.Rows[cnt]["whatsappno"]);
                        clientmasterdto.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        clientmasterdto.website = clsgen.Null2Str(dt.Rows[cnt]["website"]);
                        clientmasterdto.panno = clsgen.Null2Str(dt.Rows[cnt]["panno"]);
                        clientmasterdto.gstno = clsgen.Null2Str(dt.Rows[cnt]["gstno"]);
                        clientmasterdto.gowramember = clsgen.Null2Str(dt.Rows[cnt]["gowramember"]);
                        clientmasterdto.gowramemberno = clsgen.Null2Str(dt.Rows[cnt]["gowramemberno"]);

                        clientmasterdto.owneremail = clsgen.Null2Str(dt.Rows[cnt]["owneremail"]);
                        clientmasterdto.executiveemail = clsgen.Null2Str(dt.Rows[cnt]["executiveemail"]);
                        clientmasterdto.executivename = clsgen.Null2Str(dt.Rows[cnt]["executivename"]);
                        clientmasterdto.executiveno = clsgen.Null2Str(dt.Rows[cnt]["executiveno"]);
                        clientmasterdto.landlineno = clsgen.Null2Str(dt.Rows[cnt]["landlineno"]);
                        clientmasterdto.townname = clsgen.Null2Str(dt.Rows[cnt]["townname"]);
                        clientmasterdto.area = clsgen.Null2Str(dt.Rows[cnt]["area"]);
                        clientmasterdto.clientdescr = clsgen.Null2Str(dt.Rows[cnt]["clientdescr"]);
                        clientmasterdto.clientlogo = clsgen.Null2Str(dt.Rows[cnt]["clientlogo"]);

                        clientmasterdto.ownerwhatsapp = false;
                        if (Convert.ToBoolean(dt.Rows[0]["ownerwhatsapp"]) == true) { clientmasterdto.ownerwhatsapp = true; }
                        
                        clientmasterdto.executivewhatsapp = false;
                        if (Convert.ToBoolean(dt.Rows[0]["executivewhatsapp"]) == true) { clientmasterdto.executivewhatsapp = true; }

                    }
                }

                List<clientcategoryDTO> dto = new List<clientcategoryDTO>();

                sqlstr = "";
                sqlstr = " select dtlid,clientid,categoryid,mstcategory.categoryname from clientcategory  inner join mstcategory on (clientcategory.categoryid=mstcategory.id) " +
                                    " where isnull(clientcategory.delflg,0) = 0 and clientid = '" + Id + "' ";
                DataTable dt1 = clsgen.FillDataTable(sqlstr, "clientcategory", constr);
                if(dt1.Rows.Count>0)
                {
                    for (int cnt = 0; cnt < dt1.Rows.Count; cnt++)
                    {
                        clientcategoryDTO obj = new clientcategoryDTO();

                        obj.dtlid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["dtlid"]));
                        obj.clientid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["clientid"]));
                        obj.categoryid = Guid.Parse(clsgen.Null2Str(dt1.Rows[cnt]["categoryid"]));
                        obj.categoryname = clsgen.Null2Str(dt1.Rows[cnt]["categoryname"]);

                        dto.Add(obj);
                    }
                }
                clientmasterdto.detail = dto;

                return clientmasterdto;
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

        public IEnumerable<clientmasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<clientmasterlist> clientmasterdto = new List<clientmasterlist>();

                sqlstr = "";
                sqlstr = " select * from clientmasterlist ";
                dt = clsgen.FillDataTable(sqlstr, "clientmaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        clientmasterlist data = new clientmasterlist();

                        data.clientid = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["clientid"]));
                        data.clientcode = clsgen.Null2lng(dt.Rows[cnt]["clientcode"]);
                        data.clientname = clsgen.Null2Str(dt.Rows[cnt]["clientname"]);
                        data.cityname = clsgen.Null2Str(dt.Rows[cnt]["cityname"]);
                        data.statename = clsgen.Null2Str(dt.Rows[cnt]["statename"]);
                        data.contactperson = clsgen.Null2Str(dt.Rows[cnt]["contactperson"]);
                        data.contactno = clsgen.Null2Str(dt.Rows[cnt]["contactno"]);
                        data.executivename = clsgen.Null2Str(dt.Rows[cnt]["executivename"]);
                        data.executiveno = clsgen.Null2Str(dt.Rows[cnt]["executiveno"]);
                        data.emailid = clsgen.Null2Str(dt.Rows[cnt]["emailid"]);
                        data.website = clsgen.Null2Str(dt.Rows[cnt]["website"]);

                        clientmasterdto.Add(data);

                    }
                }

                return clientmasterdto;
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

        public int SaveData(clientmasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";

            try
            {

                Guid pid ;
                long clientcode = 0;
                if (entity.clientid == Guid.Empty)
                {
                    clientcode= clsgen.GetMaxValueId("clientmaster", "clientcode", constr);

                    int count = _Context.clientmaster.Where(c => c.clientname == entity.clientname & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var clientmaster = new clientmaster()
                        {
                            clientid = Guid.NewGuid(),
                            clientcode = clientcode,
                            clientname = entity.clientname,
                            clientaddr=entity.clientaddr,
                            businesstypeid = entity.businesstypeid,
                            cityid=entity.cityid,
                            pincode = entity.pincode,
                            stateid = entity.stateid,
                            countryid = entity.countryid,
                            phoneno=entity.phoneno,
                            contactperson= entity.contactperson,
                            contactno = entity.contactno,
                            whatsappno = entity.whatsappno,
                            emailid = entity.emailid,
                            website = entity.website,
                            panno = entity.panno,
                            gstno = entity.gstno,
                            gowramember = entity.gowramember,
                            gowramemberno = entity.gowramemberno,
                            executivename = entity.executivename,
                            executiveno = entity.executiveno,
                            landlineno = entity.landlineno,
                            townname = entity.townname,
                            area = entity.area,
                            clientdescr = entity.clientdescr,
                            clientlogo = entity.clientlogo,
                            owneremail=entity.owneremail,
                            ownerwhatsapp = entity.ownerwhatsapp,
                            executiveemail = entity.executiveemail,
                            executivewhatsapp = entity.executivewhatsapp,
                            clientpassword = EncryptDecrypt.Encrypt("12345"),
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };

                        pid = clientmaster.clientid;
                        _Context.Add(clientmaster);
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
                    int count = _Context.clientmaster.Where(c => c.clientname == entity.clientname && c.clientid != entity.clientid).Count();
                    if (count == 0)
                    {
                        var clientmaster = _Context.clientmaster.Where(c => c.clientid == entity.clientid).FirstOrDefault();
                        clientmaster.clientname = entity.clientname;
                        clientmaster.clientaddr = entity.clientaddr;
                        clientmaster.businesstypeid = entity.businesstypeid;
                        clientmaster.cityid = entity.cityid;
                        clientmaster.pincode = entity.pincode;
                        clientmaster.stateid = entity.stateid;
                        clientmaster.countryid = entity.countryid;
                        clientmaster.phoneno = entity.phoneno;
                        clientmaster.contactperson = entity.contactperson;
                        clientmaster.contactno = entity.contactno;
                        clientmaster.whatsappno = entity.whatsappno;
                        clientmaster.emailid = entity.emailid;
                        clientmaster.website = entity.website;
                        clientmaster.panno = entity.panno;
                        clientmaster.gstno = entity.gstno;
                        clientmaster.gowramember = entity.gowramember;
                        clientmaster.gowramemberno = entity.gowramemberno;
                        clientmaster.executivename = entity.executivename;
                        clientmaster.executiveno = entity.executiveno;
                        clientmaster.landlineno = entity.landlineno;
                       clientmaster.townname = entity.townname;
                        clientmaster.area = entity.area;
                        clientmaster.clientdescr = entity.clientdescr;
                        clientmaster.clientlogo = entity.clientlogo;
                        clientmaster.owneremail = entity.owneremail;
                        clientmaster.ownerwhatsapp = entity.ownerwhatsapp;
                        clientmaster.executiveemail = entity.executiveemail;
                        clientmaster.executivewhatsapp = entity.executivewhatsapp;
                        clientmaster.updatedby = entity.updatedby;
                        clientmaster.updateddatetime = DateTime.Now;
                        _Context.SaveChanges();

                        pid = entity.clientid;
                        output = 1;
                    }
                    else
                    {
                        output = 2;
                    }
                }

                string deletedtldata_1 = "";

                if (entity.detail != null)
                {
                    foreach (var item in entity.detail)
                    {
                        if (item.dtlid == Guid.Empty)
                        {

                            Guid dtlid = Guid.Empty;

                            dtlid = Guid.NewGuid();
                            deletedtldata_1 += "'" + dtlid + "', ";

                            sqlstr = "";
                            sqlstr = " insert into clientcategory (dtlid,clientid,categoryid,addedby,addeddate,delflg) values ( " +
                                " '" + dtlid + "', '" + pid + "',  '" + item.categoryid + "', '" + entity.addedby + "', '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "' , '0')  ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);
                        }
                        else
                        {

                            deletedtldata_1 += "'" + item.dtlid + "', ";

                            sqlstr = "";
                            sqlstr = " update clientcategory set " +
                                                " categoryid = '" + item.categoryid + "', " +
                                                " updatedby = '" + item.addedby + "', " +
                                                " updateddatetime = '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "' " +
                                                " where dtlid = '" + item.dtlid + "'  ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                        }
                    }
                }

                if (!String.IsNullOrEmpty(deletedtldata_1))
                {
                    deletedtldata_1 = deletedtldata_1.Remove(deletedtldata_1.Length - 2, 1);

                    sqlstr = "";
                    sqlstr = " update clientcategory set delflg = 1, delby = '" + entity.addedby + "', " +
                                        " deldatetime = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' " +
                                        " where  dtlid not in  (" + Convert.ToString(deletedtldata_1) + ")  " +
                                        " and clientid = '" + entity.clientid + "' ";
                    clsgen.ExecuteMsSqlCommand(sqlstr, constr);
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
