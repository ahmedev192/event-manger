using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface IeventcategoryService
    {

        eventcategoryDTO GetById(Guid Id);

        IEnumerable<eventcategorylist> GetAllList();

        int SaveData(eventcategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
