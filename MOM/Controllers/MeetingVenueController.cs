using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("MeetingVenue")]
    public class MeetingVenueController : Controller
    {
        [Route("MeetingVenueList")]
        [Route("meeting-Venue-list")]
        public IActionResult MeetingVenueList()
        {
            return View();
        }
       
        [Route("AddEdit/{meetingvenueid?}")]
        [Route("MeetingVenueAddEdit")]
        public IActionResult MeetingVenueAddEdit(int? meetingvenueid)
        {
            if (meetingvenueid != null)
            {
                return Content($"Add/Edit Meeting Venue ID = {meetingvenueid}");
            }
            else
            {
                return View();
            }
        }
        public IActionResult MeetingVenueDelete()
        {
            return RedirectToAction("MeetingVenueList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MeetingVenueModal model)
        {
            ModelState.Remove("MeetingVenueName");

            if (string.IsNullOrEmpty(model.MeetingVenueName))
            {
                ModelState.AddModelError("MeetingVenueName", "Meeting Venue Name Cannot be Null OR Empty");
            }
            if (!ModelState.IsValid)
            {
                return View("MeetingVenueAddEdit", model);
            }
            return RedirectToAction("MeetingVenueList", model);
        }
    }
}
