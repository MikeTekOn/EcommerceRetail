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
        _obj = _appContext.Set<T>();
    }
    
    public async Task<List<T>> GetAll()
    {
        return await _obj.ToListAsync();
    }
    
    public async Task<T> GetById(long Id)
    {
        return await _obj.FindAsync(Id);
    }

  
    public void AddEntity(T Entity)
    {
        _obj.AddAsync(Entity);
        _appContext.SaveChanges();

    }
    
    public void UpdateEntity(T Entity)
    {
        _appContext.Entry(Entity).State = EntityState.Modified;
        _appContext.SaveChanges();
    }

    public void DeleteEntity(T Entity)
    {
        _obj.Remove(Entity);
        _appContext.SaveChanges();
    }
}