using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface ImstcategoryRepository
    {
        mstcategoryDTO GetById(Guid Id);

        IEnumerable<mstcategorylist> GetAllList();

        int SaveData(mstcategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
