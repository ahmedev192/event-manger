using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Interface
{
    public interface ICommonService
    {
        DdlPropertyModel GetMultipleComboValue(Guid centreid, string mstname);


    }
}
