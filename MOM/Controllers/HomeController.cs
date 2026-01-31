using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MOM.Models;

namespace MOM.Controllers
{
    [Route("Home")]
    public class HomeController : Controller
    {
        [Route("~/")]
        [Route("Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
