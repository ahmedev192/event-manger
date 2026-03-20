using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ImstbusinesstypeRepository
    {
        mstbusinesstypeDTO GetById(Guid Id);

        IEnumerable<mstbusinesstypelist> GetAllList();

        int SaveData(mstbusinesstypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
