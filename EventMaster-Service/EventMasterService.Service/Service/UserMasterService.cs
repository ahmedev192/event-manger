using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.core.Entities;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventMasterService.Service.Service
{
    public class UserEventMasterService : IUserEventMasterService
    {
        private readonly IUserMasterRepository _role;
        public UserEventMasterService(IUserMasterRepository UserMasterRepository)
        {
            _role = UserMasterRepository;
        }

        public int SaveData(usermasterDTO entity)
        {
            return _role.SaveData(entity);
        }
        public usermasterDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }

        public IEnumerable<usermasterDTO> GetAllList()
        {
            return _role.GetAllList();
        }
         
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }

        public int ChangePassword(string userid, string newpass)
        {
            return _role.ChangePassword(userid, newpass);
        }
        
        public IEnumerable<userlog> GetAllListdatewise(DateTime fromdate, DateTime todate)
        {
            return _role.GetAllListdatewise(fromdate, todate);
        }

    }
}
