using Demo.BussinessLogic.DataTransfer;
using Demo.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BussinessLogic.Factory
{
    public static class DepartmentFactory
    {
        public static Department ToEntity(this CreateDepartmentDto departmentDto)
        {
            return new Department()
            {
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                Description = departmentDto.Description,
                CreateOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };
        }

        public static Department ToEntity(this UpdateDepartmentDto departmentDto) {
            return new Department()
            {
                Id = departmentDto.Id,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                Description = departmentDto.Description,
                CreateOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };
        }

    }
}
