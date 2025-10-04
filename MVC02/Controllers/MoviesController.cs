using Microsoft.AspNetCore.Mvc;
using MVC02.Models;

namespace MVC02.Controllers
{
    public class MoviesController : Controller
    {
        public string Index()
        {
            return "Hello from Index";
        }

        [HttpGet]
          public ActionResult Getmovie(int? id)
        {
            //ContentResult result= new ContentResult();
            //result.Content = $"movie with id={id} is Avatar";
            //return  result ;
            //   return $"movie with id={id} is Avatar";
            //  return Content($"movie with id={id} is Avatar");
            if (id == 0)
            {
                return BadRequest();
            }
            else if (id > 100)
            {
                return NotFound();
            }
            else if (id > 0 && id < 100)
            {
                return Content($"movie with id={id} is Avatar");
            }
            else
            {
                return Content("an error");
            }

           
        }
        public IActionResult TestRedirectAction()
        {
            return Redirect("https://localhost:4433/Movies/Getmovie/10");

        }

        [HttpGet]
        public IActionResult TestModelBinding([FromHeader] int ? id )
        {
            return Content(content: $"movie with id={Movie.id} is avatar");
        }

       
    }

}