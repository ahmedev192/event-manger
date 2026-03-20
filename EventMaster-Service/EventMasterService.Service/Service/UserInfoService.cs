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
    public class UserInfoService : IUserInfoService
    {
        private readonly IUserInfoRepository _role;
        public UserInfoService(IUserInfoRepository UserInfoRepository)
        {
            _role = UserInfoRepository;
        }

        public int SaveData(userinfoDTO entity)
        {
            return _role.SaveData(entity);
        }
        public userinfoDTO GetById(Double Id)
        {
            return _role.GetById(Id);
        }
        
        public IEnumerable<userinfoDTO> GetAllList()
        {
            return _role.GetAllList();
        }
        
    }
}
