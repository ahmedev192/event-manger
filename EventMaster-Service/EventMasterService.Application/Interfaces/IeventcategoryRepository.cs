using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IeventcategoryRepository
    {
        eventcategoryDTO GetById(Guid Id);

        IEnumerable<eventcategorylist> GetAllList();

        int SaveData(eventcategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
