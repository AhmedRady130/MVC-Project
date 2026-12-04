using Demo.BussinessLogic.DataTransfer.EmployeeDtos;
using Demo.BussinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Demo.Presention.Controllers
{
    public class EmployeeController(IEmployeeService _employeeService, IWebHostEnvironment environment, ILogger<EmployeeController> logger) : Controller
    {
        #region Getall
        public  IActionResult Index(int page=1)
        {
            const int pageSize = 10;
            var result = _employeeService.GetAllEmployees(page,pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = result.TotalCount;


            return View(result.Items);
        }
        #endregion
        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateEmployeeDto employeeDto)
        {
            try
            {
                int Result = _employeeService.CreateEmployee(employeeDto);
                if (Result > 0) { return RedirectToAction(nameof(Index)); }
                else { ModelState.AddModelError(string.Empty, "Can't Create E mployee"); }

            }
            catch (Exception ex)
            {

                if (environment.IsDevelopment()) { ModelState.AddModelError(string.Empty, ex.Message); }
                else { logger.LogError(ex.Message); }
            }
            return View(employeeDto);
        }
        #endregion
        #region Details
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            return employee is null ? NotFound() : View(employee);
        }
        #endregion
        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();
            var employeeDto = new UptadedEmployeeDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                Salary = employee.Salary,
                Address = employee.Address,
                Email = employee.Email,
                Age = employee.Age,
                PhoneNumber = employee.PhoneNumber,
                IsActive = employee.IsActive,
                HiringDate = employee.HiringDate,
                Gender = employee.Gender,
                EmployeeType = employee.EmployeeType
            };
            return View(employeeDto);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, UptadedEmployeeDto employeeDto)
        {
            if (!id.HasValue || id != employeeDto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(employeeDto);
            try
            {
                var Result = _employeeService.UpdateEmployee(employeeDto);
                if (Result > 0) return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee is not Updated");
                    return View(employeeDto);
                }
            }
            catch (Exception ex)
            {

                if (environment.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(employeeDto);

                }
                else
                {
                    logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }

        }
        #endregion
        #region Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                var Deleted = _employeeService.DeleteEmployee(id);
                if (Deleted) return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee is Not Deleted");
                    return RedirectToAction(nameof(Delete), new { id = id });
                }
            }
            catch (Exception ex)
            {
                {
                    if (environment.IsDevelopment()) return RedirectToAction(nameof(Index));
                    else
                    {
                        logger.LogError(ex.Message);
                        return View("Error", ex);
                    }
                }
            }
            #endregion
        }
    }
}
