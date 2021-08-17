using System.Collections.Generic;

namespace MySiteShared.Services.Interfaces
{
    public interface IBaseService<TReturnModel>
        where TReturnModel : class
    {
        IEnumerable<TReturnModel> GetAll();
    }
}
