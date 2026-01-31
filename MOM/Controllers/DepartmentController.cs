using Microsoft.AspNetCore.Mvc;

namespace MOM.Models
{
    [Route("department")]
    public class DepartmentController : Controller
    {
        
        [Route("DepartmentList")]
        [Route("Department-List")]
        public IActionResult DepartmentList()
        {
            return View();
        }
        [Route("AddEdit/{Departmentid?}")]
        [Route("DepartmentAddEdit")]
        public IActionResult DepartmentAddEdit(int? Departmentid)
        {
            if (Departmentid != null)
            {
                return Content($"Add/Edit Department ID = {Departmentid}");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(DepartmentModal model)
        {
            ModelState.Remove("DepartmentName");

            if (string.IsNullOrEmpty(model.DepartmentName))
            {
                ModelState.AddModelError("DepartmentName", "Department Name Cannnot be null or empty");
            }

            if (!ModelState.IsValid)
            {
                return View("DepartmentAddEdit",model);
            }
            return RedirectToAction("DepartmentList",model);
        }
    }       
}