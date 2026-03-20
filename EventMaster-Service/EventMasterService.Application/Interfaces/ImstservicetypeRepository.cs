using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ImstservicetypeRepository
    {
        mstservicetypeDTO GetById(Guid Id);

        IEnumerable<mstservicetypelist> GetAllList();

        int SaveData(mstservicetypeDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
