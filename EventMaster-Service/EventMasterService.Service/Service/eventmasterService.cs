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
    public class eventmasterService : IeventmasterService
    {
        private readonly IeventmasterRepository _role;
        public eventmasterService(IeventmasterRepository eventmasterRepository)
        {
            _role = eventmasterRepository;
        }
        public int SaveData(eventmasterDTO entity)
        {
            return _role.SaveData(entity);
        }
        
        public eventmasterDTO GetById(Guid Id)
        {
            return _role.GetById(Id);
        }
        
        public eventmasterdtl GetByDetailId(Guid Id)
        {
            return _role.GetByDetailId(Id);
        }
        
        public IEnumerable<eventmasterlist> GetAllList()
        {
            return _role.GetAllList();
        }
        
        public int Delete(DeleteDTO delentity)
        {
            return _role.Delete(delentity);
        }
    }
}
