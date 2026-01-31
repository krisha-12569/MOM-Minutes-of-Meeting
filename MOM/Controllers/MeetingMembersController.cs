using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("meetingmembers")]
    public class MeetingMembersController : Controller
    {
      
        [Route("MeetingMembersList")]
        [Route("MemberList")]
        public IActionResult MeetingMembersList()
        {
            return View();
        }



        [Route("AddEdit/{MeetingMemberid?}")]
        [Route("MeetingMembersAddEdit")]
        public IActionResult MeetingMembersAddEdit(int? MeetingMemberid)
        {
            if (MeetingMemberid != null)
            {
                return Content($"Add/Edit Meeting Member ID = {MeetingMemberid}");
            }
            else
            {
                return View();
            }
        }
        //public IActionResult MeetingMembersDelete()
        //{
        //    return RedirectToAction("MeetingMembersList");
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MeetingMemberModal model)
        {
            ModelState.Remove("IsPresent");
            ModelState.Remove("Remarks");


            if (string.IsNullOrEmpty(model.Remarks))
            {
                ModelState.AddModelError("Remarks", "Remarks cannot be null or empty");
            }
            Console.WriteLine("Req");
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Failed");
                return View("MeetingMembersAddEdit", model);
            }
            Console.WriteLine("PASSED");
            return RedirectToAction("MeetingMembersList", model);
        }
    }
}
