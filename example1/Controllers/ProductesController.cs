using example1.data;
using example1.Models;
using Microsoft.AspNetCore.Mvc;

namespace example1.Controllers
{
    public class ProductesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.categories;
            return View("Home", categories);
        }

        public ViewResult Details(int id)
        {
            var category = context.categories.Find(id);
            return View("Details",category);

        }

        public ViewResult Create()
        {
            return View("Create");
        }

        public ViewResult Store(category request)
        {
            context.categories.Add(request);
            context.SaveChanges();
            return View("Create");
        }

        public ViewResult Delete(int id)
        {
            var category = context.categories.Find(id);
            context.categories.Remove(category);
            context.SaveChanges();

            var categories = context.categories;
            return View("Home", categories);
        }
    }
} 
