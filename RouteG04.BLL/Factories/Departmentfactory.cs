using RouteG04.BLL.DTOS;
using RouteG04.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouteG04.BLL.Factories
{
    public static class Departmentfactory
    {
        public static Departmentdto Todepartmentdto(this Department department)
        {
            return new Departmentdto
            {

                DeptId = department.Id,
                Name = department.Name,

                Code = department.Code,
                DatetOfCreation = department.CreatedOn
            };
        }
        public static Departmentdetailsdto Todepartmentdetailsdto(this Department d)
        {
            return new Departmentdetailsdto()
            {
                DeptId = d.Id,
                Name = d.Name,
                Description = d.Description,
                Code = d.Code,
                DatetOfCreation = d.CreatedOn,

            };


        }

        public static Department ToEntity(this CreatedDepartmentdto departmentdto)
        {
            return new Department()
            {

                Name = departmentdto.Name,
                Description = departmentdto.Description,
                Code = departmentdto.Code,
                CreatedOn = departmentdto.DatetOfCreation 
            };
        }


        public static Department ToEntity(this UpdatedDepartmentdto departmentdto)
        {
            return new Department()
            {
                Id = departmentdto.Id,
                Name = departmentdto.Name,
                Description = departmentdto.Description,
                Code = departmentdto.Code,
                CreatedOn = departmentdto.DatetOfCreation 
            };
        }
    }
}

