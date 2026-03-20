using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{

    public interface ImstbusinesscategoryService
    {

        mstbusinesscategoryDTO GetById(Guid Id);

        IEnumerable<mstbusinesscategorylist> GetAllList();

        int SaveData(mstbusinesscategoryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
