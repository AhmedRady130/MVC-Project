using Demo.BussinessLogic.DataTransfer;
using Demo.BussinessLogic.Services;
using Demo.DataAccess.Repostries;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presention.Controllers
{
    public class DepartmentController : Controller
    {
        #region Constructor
        private readonly IDepartmentService departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }
        #endregion
        #region Get All
        //GetAll
        public IActionResult Index()
        {
            var Departments = departmentService.GetAllDepartments();
            return View(Departments);
        }

        #endregion
        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateDepartmentDto departmentDto)
        {
            if (ModelState.IsValid)
            {
                int result = departmentService.AddDepartment(departmentDto);

                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(departmentDto);
        } 
        #endregion
        #region GetById
        [HttpGet]
        public IActionResult Details(int id)
        {
            var department = departmentService.GetDepartmentById(id);

            if (department is null)
            {
                return NotFound();
            }

            return View(department);
        }
        #endregion
        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = departmentService.GetDepartmentById(id);

            if (department is null)
                return NotFound();

            var departmentToEdit = new UpdateDepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
            };

            return View(departmentToEdit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateDepartmentDto departmentDto)
        {
            if (ModelState.IsValid)
            {
                int result = departmentService.UpdateDepartment(departmentDto);

                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(departmentDto);
        }
        #endregion
        #region Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var department = departmentService.GetDepartmentById(id);

            if (department is null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            bool result = departmentService.DeleteDepartment(id);

            if (result)
                return RedirectToAction(nameof(Index));

            return NotFound();
        } 
        #endregion
    }
}
