using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index() 
        {
            return View();
        }

        public IActionResult GetMovieData(int id)
        {
            return Json(new Movies { Id = 1 , Title = "EndGame" , Bio = "Marvel Movie Released In 2020" });
        }

        public IActionResult GetGoogle()
        {
            return Redirect("https://www.google.com");
        }
        public IActionResult GetMoviePage()
        {
            return RedirectToAction("Index");
        }
        public IActionResult DownloadRouteimg()
        {
            var image = System.IO.File.ReadAllBytes("C:\\Users\\ENJAZ\\source\\repos\\WebApplication1\\WebApplication1\\wwwroot\\Assets\\1767203567309.jfif");
            return File(image , "image/jpg");
        }
        public IActionResult MovieContent()
        {
            return Content("Welcome To Movie Controller");
        }

    }
}
