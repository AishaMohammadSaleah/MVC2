using Microsoft.AspNetCore.Mvc;

namespace Session1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult GetAll()
        {

            return View("Index");
        }

        public ViewResult Create()
        {
            return View("Create");
        }

        public ViewResult Details()
        {
            return View("Details");
        }
    }
}