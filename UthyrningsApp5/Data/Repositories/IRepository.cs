namespace UthyrningsApp5.Data.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();
        IEnumerable<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void SaveChanges();

        // Asynkront
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task<int> SaveChangesAsync();
    }
}
