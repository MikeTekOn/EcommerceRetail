namespace EcommerceRetail.Repository.InterfaceRepository;

public interface IRepository<T> where T:class
{
    public  Task<List<T>> GetAll();
    public Task<T> GetById(long Id);
    public void AddEntity(T Entity);
    public void  UpdateEntity(T Entity);
    public void DeleteEntity(T Entity);
}