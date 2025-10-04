using Microsoft.AspNetCore.Mvc;
using Session1.Data;
using Session1.Models;

namespace Session1.Controllers
{
    public class CategoriesController : Controller
    {

        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()//the function that display all Data usualy called Index
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
        public ViewResult Details(int id)
        {
            var category = context.Categories.Find(id);
            return View("Details", category);
        }


        public ViewResult Create()
        {
            return View("Create",new Category());
        }

        public  ActionResult Store( Category request)
        {
            if(ModelState.IsValid == true)
            {
                context.Categories.Add(request);
                context.SaveChanges();
                var categories = context.Categories.ToList();
                return RedirectToAction("Index");
              
            }
            return View("Create",request);
        }
        public ActionResult StoreUpdates(Category request)
        {
            if (ModelState.IsValid == true)
            {
                var category = context.Categories.Find(request.Id);
            
                    category.Name = request.Name;
                    category.Description = request.Description;
                    context.SaveChanges();
              
                return RedirectToAction("Index");
            }
            return View("Edit", request);
        }

        public RedirectToActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
                context.Categories.Remove(category);
                context.SaveChanges();

            return RedirectToAction("Index");
        }

        public ViewResult Edit(int id)
        {
            var category = context.Categories.Find(id);

            return View("Edit", category);
        }
    } }
