using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            ViewBag.Message = $"Employee {emp.Name} from {emp.Dept} (Salary: {emp.Salary}) added successfully!";
            return View();
        }
    }
}
