using PrimeVideo.Infrastructure.Models.HTTP;
using PrimeVideo.Infrastructure.Models;

namespace PrimeVideo.Infrastructure.Contracts
{
    public interface IMovieService
    {
        Task<Response<List<MovieModel>>> GetAllAsync();
        Task<Response<MovieModel>> GetByIdAsync(int id);
        Task<Response<MovieModel>> CreateAsync(MovieModel model);
        Task<Response<bool>> DeleteAsync(int id);
    }
}