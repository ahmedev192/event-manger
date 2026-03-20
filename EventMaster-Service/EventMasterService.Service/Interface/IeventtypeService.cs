using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface IeventtypeService
    {

        eventtypeDTO GetById(Guid Id);

        IEnumerable<eventtypelist> GetAllList();

        int SaveData(eventtypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
