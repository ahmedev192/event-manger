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
    public class inventorymasterRepository : IinventorymasterRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DBContext _Context;
        private readonly IMapper _mapper;

        public inventorymasterRepository(IConfiguration configuration, DBContext Context, IMapper mapper)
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
                clsgen.DeleteData("inventorymaster", "id", clsgen.Null2Str(delentity.id), delentity.delby, constr);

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

        public inventorymasterDTO GetById(Guid Id)
        {
            inventorymasterDTO model = new inventorymasterDTO();
            var constr = _configuration.GetConnectionString("DefaultConnection");

            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;

            try
            {
                inventorymasterDTO inventorymasterdto = new inventorymasterDTO();

                sqlstr = "";
                sqlstr = " select * from inventorymaster " +
                                "  where isnull(delflg,0) = 0 and id='" + Id + "' ";
                dt = clsgen.FillDataTable(sqlstr, "inventorymaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {

                        inventorymasterdto.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        inventorymasterdto.itemcode = clsgen.Null2Str(dt.Rows[cnt]["itemcode"]);
                        inventorymasterdto.itemcategory = clsgen.Null2Str(dt.Rows[cnt]["itemcategory"]);
                        inventorymasterdto.itemname = clsgen.Null2Str(dt.Rows[cnt]["itemname"]);
                        inventorymasterdto.itemlength = clsgen.Null2lng(dt.Rows[cnt]["itemlength"]);
                        inventorymasterdto.itemwidth = clsgen.Null2lng(dt.Rows[cnt]["itemwidth"]);
                        inventorymasterdto.paddingsize = clsgen.Null2lng(dt.Rows[cnt]["paddingsize"]);
                        inventorymasterdto.itemprice = clsgen.Null2Dbl(dt.Rows[cnt]["itemprice"]);
                        inventorymasterdto.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);
                        inventorymasterdto.itemphoto1 = clsgen.Null2Str(dt.Rows[cnt]["itemphoto1"]);
                        inventorymasterdto.itemphoto2 = clsgen.Null2Str(dt.Rows[cnt]["itemphoto2"]);

                    }
                }

                return inventorymasterdto;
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

        public IEnumerable<inventorymasterlist> GetAllList()
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            string sqlstr = "";
            DataTable dt;
            try
            {
                List<inventorymasterlist> inventorymasterdto = new List<inventorymasterlist>();

                sqlstr = "";
                sqlstr = " select * from inventorymasterlist ";
                dt = clsgen.FillDataTable(sqlstr, "inventorymaster", constr);
                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        inventorymasterlist data = new inventorymasterlist();

                        data.id = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"]));
                        data.itemcode = clsgen.Null2Str(dt.Rows[cnt]["itemcode"]);
                        data.itemcategory = clsgen.Null2Str(dt.Rows[cnt]["itemcategory"]);
                        data.itemname = clsgen.Null2Str(dt.Rows[cnt]["itemname"]);
                        data.itemlength = clsgen.Null2lng(dt.Rows[cnt]["itemlength"]);
                        data.itemwidth = clsgen.Null2lng(dt.Rows[cnt]["itemwidth"]);
                        data.paddingsize = clsgen.Null2lng(dt.Rows[cnt]["paddingsize"]);
                        data.itemprice = clsgen.Null2Dbl(dt.Rows[cnt]["itemprice"]);
                        data.recstatus = clsgen.Null2Str(dt.Rows[cnt]["recstatus"]);

                        inventorymasterdto.Add(data);

                    }
                }

                return inventorymasterdto;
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

        public int SaveData(inventorymasterDTO entity)
        {
            int output = 0, codes = 0;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {
                if (entity.id == Guid.Empty)
                {
                    int count = _Context.inventorymaster.Where(c => c.itemname == entity.itemname.Trim() & c.delflg == false).Count();
                    if (count == 0)
                    {
                        var inventorymaster = new inventorymaster()
                        {
                            id = Guid.NewGuid(),
                            itemcode = entity.itemcode,
                            itemcategory = entity.itemcategory,
                            itemname = entity.itemname,
                            itemlength = entity.itemlength,
                            itemwidth = entity.itemwidth,
                            paddingsize = entity.paddingsize,
                            itemprice = entity.itemprice,
                            recstatus = entity.recstatus,
                            addedby = entity.addedby,
                            addeddate = DateTime.Now,
                            delflg = false,
                        };
                        _Context.Add(inventorymaster);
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
                    int count = _Context.inventorymaster.Where(c => c.itemname == entity.itemname.Trim() && c.id != entity.id).Count();
                    if (count == 0)
                    {
                        var inventorymaster = _Context.inventorymaster.Where(c => c.id == entity.id).FirstOrDefault();
                        inventorymaster.itemcode = entity.itemcode;
                        inventorymaster.itemcategory = entity.itemcategory;
                        inventorymaster.itemname = entity.itemname;
                        inventorymaster.itemlength = entity.itemlength;
                        inventorymaster.itemwidth = entity.itemwidth;
                        inventorymaster.paddingsize = entity.paddingsize;
                        inventorymaster.itemprice = entity.itemprice;
                        inventorymaster.recstatus = entity.recstatus;
                        inventorymaster.updatedby = entity.updatedby;
                        inventorymaster.updateddatetime = DateTime.Now;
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
