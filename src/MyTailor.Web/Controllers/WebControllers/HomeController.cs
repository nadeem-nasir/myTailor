using Microsoft.AspNetCore.Mvc;

namespace MyTailor.Web.Controllers.WebControllers
{
    public class HomeController : BaseWebController
    {
        //private readonly IEmailSender _emailSender;
        //public HomeController(IEmailSender emailSender)
        //{
        //    _emailSender = emailSender;

        //}
        public IActionResult Index()
        {
            //var t = _emailSender.SendWelcomeEmail("m.nadeem.nasir@gmail.com", "Nadeem").Result;
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
