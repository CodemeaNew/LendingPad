using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Common;

namespace Data.Repositories
{
    [AutoRegister]
    public class InMemoryProductRepository : IProductRepository
    {
        private static readonly ConcurrentDictionary<Guid, Product> _store = new ConcurrentDictionary<Guid, Product>();

        public void Save(Product entity)
        {
            _store.AddOrUpdate(entity.Id, entity, (k, v) => entity);
        }

        public void Delete(Product entity)
        {
            _store.TryRemove(entity.Id, out _);
        }

        public Product Get(Guid id)
        {
            _store.TryGetValue(id, out var v);
            return v;
        }

        public IEnumerable<Product> Get(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var q = _store.Values.AsEnumerable();
            if (!string.IsNullOrEmpty(name)) q = q.Where(p => p.Name != null && p.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrEmpty(category)) q = q.Where(p => p.Category != null && p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            if (minPrice.HasValue) q = q.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) q = q.Where(p => p.Price <= maxPrice.Value);
            return q.ToList();
        }

        public void DeleteAll()
        {
            _store.Clear();
        }
    }
}
