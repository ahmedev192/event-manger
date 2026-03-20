using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{
    public interface IStateService
    {
        statemasterDTO GetById(Guid Id);

        IEnumerable<statemasterlist> GetAllList();

        IEnumerable<statemasterDTO> GetStateList(Guid countryid);

        int SaveData(statemasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
