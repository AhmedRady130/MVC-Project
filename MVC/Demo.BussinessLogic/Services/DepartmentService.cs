using Demo.BussinessLogic.DataTransfer;
using Demo.BussinessLogic.Factory;
using Demo.DataAccess.Repostries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BussinessLogic.Services
{
    public class DepartmentService : IDepartmentService
    {
        #region Constructor
        private readonly IDepartmentRepoitory departmentRepoitory;

        public DepartmentService(IDepartmentRepoitory departmentRepoitory)
        {
            this.departmentRepoitory = departmentRepoitory;
        }
        #endregion
        //Maaping [manual-extention-automapper-mappingconstructor]
        //getall
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            var department = departmentRepoitory.GetAll();
            var deparmentsToReturn = department.Select(D => new DepartmentDto()
            {
                DeptId = D.Id,
                Name = D.Name,
                Description = D.Description,
                Code = D.Code,
                DateOfCreation = DateOnly.FromDateTime(D.CreateOn)
            });
            return deparmentsToReturn;
        }

        //GetById
        public DepartmentDetailsDto GetDepartmentById(int id)
        {
            var department = departmentRepoitory.GetById(id);
            if (department is null) return null;
            else
            {
                var departmentToreturn = new DepartmentDetailsDto()
                {
                    Id = department.Id,
                    Name = department.Name,
                    CreateOn = DateOnly.FromDateTime(department.CreateOn)
                };
                return departmentToreturn;
            }
        }

        //create
        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            var department = departmentDto.ToEntity();
            return departmentRepoitory.Add(department);
        }

        //Update
        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {
            return departmentRepoitory.Update(departmentDto.ToEntity());
        }

        //delete
        public bool DeleteDepartment(int id)
        {
            var Dept = departmentRepoitory.GetById(id);
            if (Dept is null) return false;
            else
            {
                int Result = departmentRepoitory.Remove(Dept);
                if (Result > 0) return true;
                else return false;
            }
        }

    }
}
