using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IstallbookingRepository
    {
        stallbookingDTO GetById(Guid Id);

        IEnumerable<stallbookinglist> GetAllList();
        
        IEnumerable<stallbookinglist> GetAllListdatewise(DateTime fromdate, DateTime todate);

        int SaveData(stallbookingDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
