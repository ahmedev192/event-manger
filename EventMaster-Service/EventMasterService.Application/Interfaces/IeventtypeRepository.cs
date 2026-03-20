using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IeventtypeRepository
    {
        eventtypeDTO GetById(Guid Id);

        IEnumerable<eventtypelist> GetAllList();

        int SaveData(eventtypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
