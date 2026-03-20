using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;

namespace EventMasterService.Application.Interfaces
{
    public interface ICommonRepository
    {
        DdlPropertyModel GetMultipleComboValue(Guid centreid, string mstname);
    }
}
