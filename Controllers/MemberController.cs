using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Asseessment.Controllers
{
    public class MemberController : Controller
    {
        //All requst related to member
        public IActionResult Index()
        {
            //return RedirectToRoute("Member");
            return View();

        }
        [HttpGet("Test/{id?}")]
        public IActionResult GetMemberId( int id)
        {
            return View();
        }
    }
}
