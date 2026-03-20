using EventMasterService.Application.Interfaces;
using EventMasterService.core.DTOS;
using EventMasterService.Core.DTOS;
using EventMasterService.Service.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Service.Service
{
    /// <summary>
	/// This Class is the State Service Class
	/// </summary>
	/// <RevisionHistory>Created By Mansi On 30-Dec-2021</RevisionHistory>	
    public class StateService : IStateService
    {
        private readonly IStateRepository _StateRepository;
        /// <summary>
        /// Constructor
        /// </summary>
        public StateService(IStateRepository loginRepository)
        {
            _StateRepository = loginRepository;
        }

        public int Delete(DeleteDTO delentity)
        {
            return _StateRepository.Delete(delentity);
        }

        public statemasterDTO GetById(Guid Id)
        {
            return _StateRepository.GetById(Id);
        }

        public IEnumerable<statemasterlist> GetAllList()
        {
            return _StateRepository.GetAllList();
        }

        public IEnumerable<statemasterDTO> GetStateList(Guid countryid)
        {
            return _StateRepository.GetStateList(countryid);
        }

        public int SaveData(statemasterDTO entity)
        {
            return _StateRepository.SaveData(entity);
        }
    }
}
