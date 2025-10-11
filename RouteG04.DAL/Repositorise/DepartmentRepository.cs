namespace RouteG04.DAL.Repositorise
{
    public class DepartmentRepository(ApplicationDBContext dBContext) : IDepartmentRepository
    {
        private readonly ApplicationDBContext _dBContext = dBContext;
        //private readonly ApplicationDBContext _dbContext;
        //public DepartmentRepository(ApplicationDBContext dbContext)
        //{
        //    _dbContext= dbContext;
        //}
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _dBContext.Departments.ToList();
            }
            else
            {
                return _dBContext.Departments.AsNoTracking().ToList();
            }

        }
        public Department? GetById(int id, ApplicationDBContext dbContext)
        {
            var Department = _dBContext.Departments.Find(id);
            return Department;
        }
        public int Add(Department department)
        {
            _dBContext.Departments.Add(department);
            return _dBContext.SaveChanges();
        }
        public int Update(Department department)
        {
            _dBContext.Departments.Update(department);
            return _dBContext.SaveChanges();
        }
        public int Delete(Department department)
        {
            _dBContext.Departments.Remove(department);
            return _dBContext.SaveChanges();

        }

        public object GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}