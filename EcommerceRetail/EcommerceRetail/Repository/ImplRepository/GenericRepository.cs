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
    }

    public void UpdateEntity(long id,T Entity)
    {
        T EntityModel =  _obj.FindAsync(id).Result;
        EntityModel = Entity;
        _obj.Update(EntityModel);
    }

    public void DeleteEntity(long id,T Entity)
    {
        T EntityModel =  _obj.FindAsync(id).Result;
        EntityModel = Entity;
        _obj.Remove(EntityModel);
    }
}