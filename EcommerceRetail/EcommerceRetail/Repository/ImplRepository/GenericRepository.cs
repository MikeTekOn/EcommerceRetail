using EcommerceRetail.Repository.InterfaceRepository;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRetail.Repository.ImplRepository;

public class GenericRepository<T>:IRepository<T> where T:class
{
    private readonly AppContextDb _appContext;
    private readonly DbSet<T> _obj;

    public GenericRepository(AppContextDb appContext)
    {
        _appContext = appContext;
        _obj = appContext.Set<T>();
    }
    
    /// <summary>
    /// Method to get All data from entity T
    /// </summary>
    /// <returns>List of data</returns>
    public async Task<List<T>> GetAll()
    {
        return await _obj.ToListAsync();
    }

    /// <summary>
    /// Get a single record of entity T
    /// </summary>
    /// <param name="Id"> Id of entity to get</param>
    /// <returns>Entity type T</returns>
    public async Task<T> GetById(long Id)
    {
        return await _obj.FindAsync(Id);
    }

    /// <summary>
    /// Add new record of entity T
    /// </summary>
    /// <param name="Entity">Entity data to save</param>
    public void AddEntity(T Entity)
    {
        _obj.AddAsync(Entity);
    }

    /// <summary>
    /// Update entity content
    /// </summary>
    /// <param name="Entity">Entity to updated data</param>
    public void UpdateEntity(T Entity)
    {
        _obj.Update(Entity);
    }

    /// <summary>
    /// Remove record of entity
    /// </summary>
    /// <param name="Entity">Entity T to remove</param>
    public void DeleteEntity(T Entity)
    {
        _obj.Remove(Entity);
    }
}