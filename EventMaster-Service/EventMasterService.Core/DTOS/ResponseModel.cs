using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.core.DTOS
{
    public class ReportModel
    {
        public string status { get; set; }
    }

    public class PreviewResponseModel
    {
        public int status { get; set; }
        public string details { get; set; }
    }
    
    public class PDFResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public string details { get; set; }
    }

    public class ResponseModel1
    {
        public string msgstr { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
    }

    public class PathoIncomeModel
    {
        public string totalrep { get; set; }
        public string totalinc { get; set; }
    }

    public class ResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public object details { get; set; }
    }
    public class RateResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public double chargerate { get; set; }
    }

    public class LookupvalueModel
    {
        public string name { get; set; }
        public string type { get; set; }
        public string userId { get; set; }
        public string wardId { get; set; }
        public string tblid { get; set; }
        public string mstname { get; set; }
        public string lookupname { get; set; }
    }
    public class ResponseDetailModel
    {
        public ArrayList detailArr { get; set; }

    }
    public class errormsg
    {
        public string errmsg { get; set; }
    }

    public class DdlValueModel
    {
        public string name { get; set; }
        public string id { get; set; }
        public string field { get; set; }
    }
    public class DdlPropertyModel
    {
        public List<DdlValueModel> eventmaster { get; set; }
        public List<DdlValueModel> areamaster { get; set; }
        public List<DdlValueModel> manager { get; set; }
        public List<DdlValueModel> agency { get; set; }
        public List<DdlValueModel> clientmaster { get; set; }
        public List<DdlValueModel> stallmaster { get; set; }
        public List<DdlValueModel> hallmaster { get; set; }
        public List<DdlValueModel> section { get; set; }
        public List<DdlValueModel> invitem { get; set; }
        public List<DdlValueModel> usergroupmaster { get; set; }
        public List<DdlValueModel> usermaster { get; set; }
        public List<DdlValueModel> recstatus { get; set; }
        public List<DdlValueModel> yesnoonly { get; set; }
        public List<DdlValueModel> stalllayout { get; set; }
        public List<DdlValueModel> paymentmode { get; set; }
        public List<DdlValueModel> sectiontype { get; set; }
        public List<DdlValueModel> countrymaster { get; set; }
        public List<DdlValueModel> statemaster { get; set; }
        public List<DdlValueModel> citymaster { get; set; }
        public List<DdlValueModel> eventtype { get; set; }
        public List<DdlValueModel> eventcategory { get; set; }
        public List<DdlValueModel> mstcategory { get; set; }
        public List<DdlValueModel> businesstype { get; set; }
        public List<DdlValueModel> businesscategory { get; set; }
        public List<DdlValueModel> servicetype { get; set; }

    }
}
