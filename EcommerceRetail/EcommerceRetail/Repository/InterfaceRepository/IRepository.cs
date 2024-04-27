namespace EcommerceRetail.Repository.InterfaceRepository;

public interface IRepository<T> where T:class
{
    /// <summary>
    /// Method to get All data from entity T
    /// </summary>
    /// <returns>List of data</returns>
    public  Task<List<T>> GetAll();
    
    /// <summary>
    /// Get a single record of entity T
    /// </summary>
    /// <param name="Id"> Id of entity to get</param>
    /// <returns>Entity type T</returns>
    public Task<T> GetById(long Id);
    
    /// <summary>
    /// Add new record of entity T
    /// </summary>
    /// <param name="Entity">Entity data to save</param>
    public void AddEntity(T Entity);
    
    /// <summary>
    /// Update entity content
    /// </summary>
    /// <param name="Entity">Entity to updated data</param>
    public void  UpdateEntity(T Entity);
    
    
    /// <summary>
    /// Remove record of entity
    /// </summary>
    /// <param name="Entity">Entity T to remove</param>
    public void DeleteEntity(T Entity);
}