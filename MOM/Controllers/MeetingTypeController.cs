using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("MeetingType")]
    public class MeetingTypeController : Controller
    {
        
        [Route("MeetingTypeList")]
        [Route("Meeting-Type-list")]
        public IActionResult MeetingTypeList()
        {
            return View();
        }
       
        [Route("AddEdit/{MeetingTypeid?}")]
        [Route("MeeetingTypeAddEdit")]
        public IActionResult MeetingTypeAddEdit(int? MeetingTypeid)
        {
            if (MeetingTypeid != null)
            {
                return Content($"Add/Edit Meeting Type ID = {MeetingTypeid}");
            }
            else
            {
                return View();
            }
        }
        public IActionResult MeetingTypeDelete()
        {
            return RedirectToAction("MeetingTypeList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MeetingTypeModal model)
        {
            ModelState.Remove("MeetingTypeName");
            ModelState.Remove("Remarks");

            if (string.IsNullOrEmpty(model.MeetingTypeName))
            {
                ModelState.AddModelError("MeetingTypeName", "Meeting Type Name Cannot be NULL or empty");
            }
            if (string.IsNullOrEmpty(model.Remarks))
            {
                ModelState.AddModelError("Remarks", "Remarks Cannot be NULL or empty");
            }
            if (!ModelState.IsValid)
            {
                return View("MeetingTypeAddEdit", model);
            }
            return RedirectToAction("MeetingTypeList", model);
        }
    }
}
