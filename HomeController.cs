using mvc_prodcut_ex.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvc_prodcut_ex.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Feedback()
        {
            return View(new Feedback());
        }

        [HttpPost]
        public ActionResult Feedback(Feedback model)
        {
            return View("FeedbackDetails", model);
        }

        [HttpGet]
        public ActionResult Product()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Product(Product p)
        {
            decimal price = 0;
            switch(p.ProductName)
            {
                case "Laptop":
                    price = 50000;
                    break;
                case "Mobile":
                    price = 25000;
                    break;
                case "TV":
                    price = 24000;
                    break;
            }
            p.Price = price;
            p.TotalPrice = p.Quantity * price;

            return View("ProductDetails",p);
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}