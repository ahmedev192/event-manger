using Event.Core.Entities.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Event.Core.Entities.DTO
{
    public class CommonComboDTO
    {
        public double id { get; set; }
        public string name { get; set; }
    }
    public class DdlValueModel
    {
        public string name { get; set; }
        public string  id { get; set; }
        public string field { get; set; }
    }

    public class DdlValueModeles
    {
        public string name { get; set; }
        public string id { get; set; }
        public string field { get; set; }
    }

    public class DdlPropertyModel
    {
        public List<DdlValueModel> hallmaster { get; set; }
        public List<DdlValueModel> invitem { get; set; }
        public List<DdlValueModel> usergroupmaster { get; set; }
        public List<DdlValueModel> usermaster { get; set; }
        public List<DdlValueModel> recstatus { get; set; }
        public List<DdlValueModel> section { get; set; }
        public List<DdlValueModel> yesnoonly { get; set; }
        public List<DdlValueModel> countrymaster { get; set; }
        public List<DdlValueModel> statemaster { get; set; }
        public List<DdlValueModel> citymaster { get; set; }
        public List<DdlValueModel> eventtype { get; set; }
        public List<DdlValueModel> eventcategory { get; set; }
        public List<DdlValueModel> mstcategory { get; set; }
        public List<DdlValueModel> eventmaster { get; set; }
        public List<DdlValueModel> clientmaster { get; set; }
        public List<DdlValueModel> stallmaster { get; set; }
        public List<DdlValueModel> sectiontype { get; set; }
        public List<DdlValueModel> paymentmode { get; set; }
        public List<DdlValueModel> areamaster { get; set; }
        public List<DdlValueModel> manager { get; set; }
        public List<DdlValueModel> agency { get; set; }
        public List<DdlValueModel> stalllayout { get; set; }
        public List<DdlValueModel> businesstype { get; set; }
        public List<DdlValueModel> businesscategory { get; set; }
        public List<DdlValueModel> servicetype { get; set; }

    }
}
