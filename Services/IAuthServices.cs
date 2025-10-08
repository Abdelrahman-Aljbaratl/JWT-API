using JWTAPI_Template.Models;

namespace JWTAPI_Template.Services
{
    public interface IAuthServices
    {
        Task<AuthModel> RegisterAsync(RegiseterModel model);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);
    }
}
