using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Interface
{
    public interface IreceiptentryService
    {
    
        receiptentryDTO GetById(Guid Id);

        IEnumerable<receiptentrylist> GetAllListdatewise(DateTime fromdate, DateTime todate);

        IEnumerable<stallbookinglist> GetAllPendRecList();

        int SaveData(receiptentryDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
