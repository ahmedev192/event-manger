using EventMasterService.Application.Interfaces;
using EventMasterService.core.Entities;
using EventMasterService.Core.Entities;
using EventMasterService.Service.Interface;
using System.Threading.Tasks;

namespace EventMasterService.Service.Service
{
    /// <summary>
	/// This Class is the Login Service Class
	/// </summary>
	/// <RevisionHistory>Created By Devanshi On 25-Dec-2021</RevisionHistory>	
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        public LoginService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        public LoginModel GetLoginDetails(AdminLoginModel login)
        {
            return _loginRepository.GetLoginDetails(login);
        }
    }
}
