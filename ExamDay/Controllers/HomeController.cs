using ExamDay.Models;
using Microsoft.AspNetCore.Mvc;


namespace ExamDay.Controllers
{
    public class HomeController : Controller
    {
        ProductVM productVM = new ProductVM();

        public IActionResult Index()
        {
            List<Product> products = productVM.GetProducts();
            return View(products);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            if (ModelState.IsValid)
            {
                productVM.AddProduct(product);
                return Redirect("/Home/Index");
            }
            ViewBag.Message = "some error occured";
            return View();
        }


        public IActionResult Edit(int id)
        {
            Product product = productVM.GetProduct(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                productVM.UpdateProduct(product);
                return Redirect("/Home/Index");
            }
            ViewBag.Message = "some error occured";
            return View();
        }

        public IActionResult Delete(int id)
        {
            productVM.DeleteProduct(id);
            return Redirect("/Home/Index");

        }


        public IActionResult Contact()
        {
            return View();
        }


        public IActionResult About()
        {
            return View();
        }

    }
}
