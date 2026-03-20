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
    public class UserGroupService : IUserGroupService
    {
        private readonly IUserGroupRepository _role;
        public UserGroupService(IUserGroupRepository UserGroupRepository)
        {
            _role = UserGroupRepository;
        }
        public int SaveData(usergroupmasterDTO entity)
        {
            return _role.SaveData(entity);
        }
        
        public usergroupmasterDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<usergroupmasterDTO> GetAllList()
        {
            return _role.GetAllList();
        }
        
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }
    }
}
