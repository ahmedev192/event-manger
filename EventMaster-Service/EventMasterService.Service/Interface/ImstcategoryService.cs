using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface ImstcategoryService
    {

        mstcategoryDTO GetById(Guid Id);

        IEnumerable<mstcategorylist> GetAllList();

        int SaveData(mstcategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
