using handsOnLab.Filters;
using handsOnLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace handsOnLab.Controllers
{
    public class HomeController : Controller
    {
        StudentViewModel svm = new StudentViewModel();


        [AuthFilter]
        public IActionResult Index()
        {
            ViewBag.Title = "Home";
            ViewBag.UserName =GetUserName();
            List<Student> students = svm.GetStudents();
            return View(students);
        }

        [AuthFilter]
        public IActionResult Create()
        {
            ViewBag.Title = "Add Student";
            ViewBag.UserName = GetUserName();
            return View();
        }

        [AuthFilter]
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                svm.AddStudent(student);
                return Redirect("/Home/Index");
            }
            else
            {
                ViewBag.Messsage = "somthing wrong with data..";
                return View(student); 
            }
        }


        [AuthFilter]
        public IActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Student";
            ViewBag.UserName = GetUserName();

            Student student = svm.GetStudent(id);
            return View(student);
        }

        [AuthFilter]
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                svm.UpdateStudent(student);
                return RedirectToAction("Index");
            }

            ViewBag.Title = "Edit Student";
            ViewBag.UserName = GetUserName();
            return View(student);
        }

       
        [AuthFilter]
        public IActionResult Delete(int id)
        {
            Student student = svm.GetStudent(id);
            return View(student);
        }

        [AuthFilter]
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            svm.DeleteStudent(id);
            return RedirectToAction("Index");
        }

        public IActionResult About()
        {
            ViewBag.Title = "About Us";
            ViewBag.UserName = GetUserName();
            return View();
        }

        


        public IActionResult Contact()
        {
            ViewBag.Title = "Contact Us";
            ViewBag.UserName = GetUserName();
            return View();
        }

        private string GetUserName()
        {
            if(HttpContext.Session.GetString("UserName") != null && HttpContext.Session.GetString("UserName") != "")
            {
                return HttpContext.Session.GetString("UserName");
            }
            else
            {
                return "Guest";
            }
        }
    }
}
