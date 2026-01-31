using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("Staff")]
    public class StaffController : Controller
    {
       
        [Route("StaffList")]
        [Route("Staff-List")]
        public IActionResult StaffList()
        {
            return View();
        }
    
        [Route("AddEdit/{Staffid?}")]
        [Route("StaffAddEdit")]
        public IActionResult StaffAddEdit(int? Staffid)
        {
            if (Staffid != null)
            {
                return Content($"Add/Edit Staff ID = {Staffid}");
            }
            else
            {
                return View();
            }
        }
        public IActionResult StaffDelete()
        {
            return RedirectToAction("StaffList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(StaffModal model)
        {
            ModelState.Remove("StaffName");
            ModelState.Remove("MobileNo");
            ModelState.Remove("EmailAddress");
            ModelState.Remove("Remarks");

            if (string.IsNullOrEmpty(model.StaffName))
            {
                ModelState.AddModelError("StaffName", "Staff Name cannot be null or empty");
            }
            if (string.IsNullOrEmpty(model.MobileNo))
            {
                ModelState.AddModelError("MobileNo", "Mobile no cannot be null or empty");
            }
            if (string.IsNullOrEmpty(model.EmailAddress))
            {
                ModelState.AddModelError("EmailAddress", "Email Address cannot be null or empty");
            }
            if (string.IsNullOrEmpty(model.Remarks))
            {
                ModelState.AddModelError("Remarks", "Remarks cannot be null or empty");
            }
            if (!ModelState.IsValid)
            {
                return View("StaffAddEdit", model);
            }
            return RedirectToAction("StaffList", model);
        }
    }
}
