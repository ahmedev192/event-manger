using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IhallmasterRepository
    {
        hallmasterDTO GetById(Guid Id);

        IEnumerable<hallmasterlist> GetAllList();

        int SaveData(hallmasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
