using Microsoft.AspNetCore.Mvc;

namespace MVC02.Controllers
{
    public class MoviesController : Controller
    {
        public string Index()
        {
            return "Hello from Index";
        }
        public void Getmovie(int? id)
        {
            
        }
        
    }
}
