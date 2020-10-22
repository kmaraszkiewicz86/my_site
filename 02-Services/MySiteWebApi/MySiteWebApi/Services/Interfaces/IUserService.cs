using System.Threading.Tasks;
using MySiteWebApi.Models;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IUserService
    {
        Task CreateAsync(UserModel userModel);
    }
}
