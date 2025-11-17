using System.Collections.Generic;
using BusinessEntities;

namespace Data.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        IEnumerable<Product> Get(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null);
        void DeleteAll();
    }
}
