using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Application.Interfaces
{
    public interface IstallmasterRepository
    {
        stallmasterDTO GetById(Guid Id);

        IEnumerable<stallmasterlist> GetAllList();
        
        IEnumerable<stallmasterlist> GetStallByEvent(Guid id, Guid bookingid);

        int SaveData(stallmasterDTO entity);

        int Delete(DeleteDTO delentity);
    }
}
