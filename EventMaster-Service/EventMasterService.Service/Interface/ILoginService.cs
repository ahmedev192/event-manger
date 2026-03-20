using EventMasterService.Core.Entities;
using System.Threading.Tasks;

namespace EventMasterService.Service.Interface
{
    /// <summary>
	/// This Class is the Login Service Class
	/// </summary>
	/// <RevisionHistory>Created By Devanshi On 25-Dec-2021</RevisionHistory>	
    public interface ILoginService 
    {
        LoginModel GetLoginDetails(AdminLoginModel login);
        
    }
}
