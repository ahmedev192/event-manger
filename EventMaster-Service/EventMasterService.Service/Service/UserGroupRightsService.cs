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
    public class UserGroupRightsService : IUserGroupRightsService
    {
        private readonly IUserGroupRightsRepository _role;
        public UserGroupRightsService(IUserGroupRightsRepository UserGroupRightsRepository)
        {
            _role = UserGroupRightsRepository;
        }

        public IEnumerable<usergrouprightsDTO> GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<rightsDTO> GetAllFormsList()
        {
            return _role.GetAllFormsList();
        }

        public int SaveData(List<usergrouprightsDTO> entity)
        {
            return _role.SaveData(entity);
        }

    }
}
