using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    public interface IUserEventMasterService
    {
        int SaveData(usermasterDTO entity);
        
        usermasterDTO GetById(Guid Id);
        
        IEnumerable<usermasterDTO> GetAllList();
         
        int Delete(DeleteDTO delentity);

        int ChangePassword(string userid, string newpass);

        IEnumerable<userlog> GetAllListdatewise(DateTime fromdate, DateTime todate);

    }
}
