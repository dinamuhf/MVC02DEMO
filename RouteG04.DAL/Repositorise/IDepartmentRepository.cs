
namespace RouteG04.DAL.Repositorise
{
    public interface IDepartmentRepository
    {
        int Add(Department department);
        int Delete(Department department);
        IEnumerable<Department> GetAll(bool withTracking = false);
        Department? GetById(int id, ApplicationDBContext dbContext);
        object GetById(int id);
        int Update(Department department);
    }
}