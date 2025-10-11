using RouteG04.BLL.DTOS;
using RouteG04.BLL.Factories;
using RouteG04.DAL.Repositorise;

namespace RouteG04.BLL.Services

{
    public class DepartementServiceBase
    {
        private readonly IDepartmentRepository _departmentRepository = departmentRepository;
        public IEnumerable<Departmentdto> GetAllDepartments()
        {
            var departments = _departmentRepository.GetAll();

            // Fix: Specify the selector function and ensure correct method/property usage
            return departments.Select(D => D.Todepartmentdto());
        }

        public Departmentdetailsdto? GetDepartmentById(int id)
        {
            var Department = _departmentRepository.GetById(id);
            return Department is null ? null : Department.ToDepartmentdetailsdto();
            {
                //if (Department == null)
                //{
                //    return null;
                //    else
                //    {
                //        var Departmenttoreturn = new Departmentdetailsdto()
                //        {
                //            DeptId = Department.Id,
                //            Name = Department.Name,
                //            Description = Department.Description,
                //            Code = Department.Code,

                //        };
                //return Department is null?null : new Departmentdetailsdto()
                //{
                //    DeptId = d.Id,
                //    Name = d.Name,
                //    Description = d.Description,
                //    Code = d.Code,


                //};
            }


        }


        public int addDepartment(CreatedDepartmentdto departmentdto)
        {
            var department = departmentdto.ToEntity();
            return _departmentRepository.Add(department);
        }


        public int UpdateDepartment(UpdatedDepartmentdto departmentdto)
        {
            return _departmentRepository.Update(departmentdto.ToEntity());

        }

        public int DeleteDepartment(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department is null) return false;
            else
            {
                int result = _departmentRepository.Delete(department);
                return result > 0 ? true : false;
            }
           

    }
}