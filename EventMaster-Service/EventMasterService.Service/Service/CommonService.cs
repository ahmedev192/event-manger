using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;

namespace EventMasterService.Service.Service
{
    public class CommonService : ICommonService
    {
        private readonly ICommonRepository _CommonRepository;
        public CommonService(ICommonRepository loginRepository)
        {
            _CommonRepository = loginRepository;
        }

        public DdlPropertyModel GetMultipleComboValue(Guid centreid, string mstname)
        {
            return _CommonRepository.GetMultipleComboValue(centreid, mstname);
        } 

    }
}
