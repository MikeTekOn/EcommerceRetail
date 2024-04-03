namespace EcommerceRetail.Service.InterfaceRepository;

public interface IService<T> where T:class
{
    public Task<List<T>> GetAll();
    public Task<T> GetById(long Id);
    public void AddEntity(T Entity);
    public void UpdateEntity(long Id, T Entity);
    public void DeleteEntity(long Id, T Entity);
}