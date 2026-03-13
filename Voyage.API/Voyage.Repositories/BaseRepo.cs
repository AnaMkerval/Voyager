using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Persistance.Context;
using Voyager.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Voyage.Repositories
{
    public class BaseRepo<T>: IBaseRepo<T> where T : class
    {
        private readonly VoyageDbContext _db;
        private readonly DbSet<T> _set;

        public BaseRepo(VoyageDbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public IQueryable<T> Query() => _set.AsQueryable();

        public Task<T?> GetByIdAsync(Guid id) => _set.FindAsync(id).AsTask();

        public Task AddAsync(T entity) => _set.AddAsync(entity).AsTask();

        public void Update(T entity)
        {
            var entry = _db.Entry(entity);
            if (entry.State == EntityState.Detached)
                _set.Attach(entity);
            entry.State = EntityState.Modified;
        }

        public void Remove(T entity) => _set.Remove(entity);

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
