using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("Meetings")]
    public class MeetingsController : Controller
    {
      
        [Route("List")]
        [Route("MeetingsList")]
        public IActionResult MeetingsList()
        {
            return View();
        }
     
        [Route("AddEdit/{Meetingsid?}")]
        [Route("MeetingsAddEdit")]
        public IActionResult MeetingsAddEdit(int? Meetingsid)
        {
            if (Meetingsid != null)
            {
                return Content($"Add/Edit Meeting ID = {Meetingsid}");
            }
            else
            {
                return View();
            }
        }
        public IActionResult MeetingsDelete()
        {
            return RedirectToAction("MeetingsList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MeetingsModal model)
        {


            ModelState.Remove("MeetingDate");
            ModelState.Remove("MeetingDescription");
            ModelState.Remove("DocumentPath");

            //if (!model.MeetingDate.HasValue)
            //{
            //    ModelState.AddModelError("MeetingDate", "Meeting Date Can't be null or empty");
            //}

            if (string.IsNullOrEmpty(model.MeetingDescription))
            {
                ModelState.AddModelError("MeetingDescription", "Meeting Description Can't be null or empty");
            }
            if (string.IsNullOrEmpty(model.DocumentPath))
            {
                ModelState.AddModelError("DocumentPath", "Document Path Can't be null or empty");
            }

            if (!ModelState.IsValid)
            {
              
                return View("MeetingsAddEdit", model);
            }
          
            return RedirectToAction("MeetingsList", model);
        }
    }
}