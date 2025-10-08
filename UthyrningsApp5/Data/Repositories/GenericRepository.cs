using Microsoft.EntityFrameworkCore;
using UthyrningsApp5.Data;
using System;
using System.Linq;

namespace UthyrningsApp5.Data.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _ctx;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext ctx)
        {
            _ctx = ctx;
            _dbSet = ctx.Set<T>();
        }

        public IQueryable<T> Query() => _dbSet.AsQueryable();
        public IEnumerable<T> GetAll() => _dbSet.ToList();
        public T GetById(int id) => _dbSet.Find(id);
        public void Add(T entity) => _dbSet.Add(entity);
        public void Update(T entity) => _dbSet.Update(entity);
        public void Delete(T entity) => _dbSet.Remove(entity);
        public void SaveChanges() => _ctx.SaveChanges();

        // Asynkront
        public Task<List<T>> GetAllAsync() => _dbSet.ToListAsync();
        public Task<T> GetByIdAsync(int id) => _dbSet.FindAsync(id).AsTask();
        public Task AddAsync(T entity) => _dbSet.AddAsync(entity).AsTask();
        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
    }
}
