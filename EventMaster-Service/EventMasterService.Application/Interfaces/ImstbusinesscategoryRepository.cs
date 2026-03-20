using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ImstbusinesscategoryRepository
    {
        mstbusinesscategoryDTO GetById(Guid Id);

        IEnumerable<mstbusinesscategorylist> GetAllList();

        int SaveData(mstbusinesscategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
