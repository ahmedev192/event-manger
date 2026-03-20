using EventMasterService.Core.Entities;

namespace EventMasterService.Application.Interfaces
{
    /// <summary>
	/// This Class is the Login Service Repository
	/// </summary>
	/// <RevisionHistory>Created By Devanshi On 25-Dec-2021</RevisionHistory>	
    public interface ILoginRepository 
    {
        LoginModel GetLoginDetails(AdminLoginModel login);
    }
}
