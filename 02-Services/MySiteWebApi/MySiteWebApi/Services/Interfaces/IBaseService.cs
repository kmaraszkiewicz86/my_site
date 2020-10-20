using System.Collections.Generic;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IBaseService<TReturnModel>
        where TReturnModel : class
    {
        IEnumerable<TReturnModel> GetAll();
    }
}
