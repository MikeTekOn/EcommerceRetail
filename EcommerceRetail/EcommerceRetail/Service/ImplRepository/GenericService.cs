using EcommerceRetail.Repository.InterfaceRepository;
using EcommerceRetail.Service.InterfaceRepository;

namespace EcommerceRetail.Service.ImplRepository;

/// <summary>
/// This class implement in generic way the service 
/// </summary>
public class GenericService<T, E>:IService<T> where T:class
                                              where E:class
{

    private readonly IRepository<T> _repository;

    public GenericService(IRepository<T> repository)
    {
        _repository = repository;
    }

    
    /// <summary>
    /// Get all Records of entity
    /// </summary>
    /// <returns>List of entity</returns>
    public async Task<List<T>> GetAll()
    {
        return await _repository.GetAll();
    }

    /// <summary>
    /// Get a entity by id
    /// </summary>
    /// <param name="Id"> Id to want get entity</param>
    /// <returns> Entity</returns>
    public async Task<T> GetById(long Id)
    {
        return await _repository.GetById(Id);
    }
    
    /// <summary>
    /// Save new record
    /// </summary>
    /// <param name="Entity">Entity you want save</param>
    public void AddEntity(T Entity)
    {
        _repository.AddEntity(Entity);
    }
    
    /// <summary>
    /// Update data of record
    /// </summary>
    /// <param name="Id">Id of record you want update</param>
    /// <param name="Entity">Object you want update</param>
    public void UpdateEntity(long Id, T Entity)
    {
        _repository.UpdateEntity(Id,Entity);
    }

    /// <summary>
    ///  Remove data of DB
    /// </summary>
    /// <param name="Id">Id of record you want remove</param>
    /// <param name="Entity">Object you want update</param>
    public void DeleteEntity(long Id, T Entity)
    {
        _repository.DeleteEntity(Id, Entity);
    }
}