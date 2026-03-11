using PrimeVideo.Infrastructure.Models.HTTP;
using PrimeVideo.Infrastructure.Models;

namespace PrimeVideo.Infrastructure.Contracts
{
    public interface IUserService
    {
        Task<Response<List<UserModel>>> GetAllAsync();
        Task<Response<UserModel>> GetByIdAsync(int id);
        Task<Response<UserModel>> CreateAsync(UserModel model);
        Task<Response<bool>> DeleteAsync(int id);
    }
}