using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{
    public interface IhallmasterService
    {
    
        hallmasterDTO GetById(Guid Id);

        IEnumerable<hallmasterlist> GetAllList();

        int SaveData(hallmasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
