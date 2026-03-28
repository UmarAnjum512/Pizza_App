using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pizza_App.Models;

namespace Pizza_App.Controllers
{
    public class HomeController : Controller
    {


        public readonly Models.ApplicationDbContext db;
        private readonly IWebHostEnvironment env;
        public HomeController(Models.ApplicationDbContext _db, IWebHostEnvironment env)
        {
            db = _db;
            this.env = env;
        }

        public async Task<IActionResult> Index()
        {
            var list = await db.Products.ToListAsync();
            return View(list);
            //return View();
        }

        //public  IActionResult Menu()
        //{
        //    return View();
        //}
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Blogs()
        {
            return View();
        }
        public IActionResult Blog_Single()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }

        public async Task<IActionResult> Menu()
        {
            var list = await db.Products.ToListAsync();
            return View(list);
        }



        //Get Login Section
        public async Task<IActionResult> Login()
        {
            var User = await db.Users.FirstOrDefaultAsync();
            return View(User);
        }

        //Get Register Section
        public ActionResult Register()
        {
            return View();
        }

        //Register Sections Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Users users)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(users);
                db.SaveChanges();
                return RedirectToAction(nameof(Login));
            }
            return View();
        }

        //Login Section
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user != null)
            {
                // Session set
                HttpContext.Session.SetString("IsLogged", "true");
                HttpContext.Session.SetString("UserName", user.First_Name);
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Role", user.Role);

                // 👉 Role based redirect
                if (user.Role == "admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Email ya Password wrong hai!";
            return View();

        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View();   // page show karega
        }

        //registration end



        //Addtocart section

        public IActionResult AddToCart(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please Login First!";
                return RedirectToAction("Login", "Home");
            }

            var product = db.Products.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }

        //  PLACE ORDER 

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(int productId, int quantity, string address, string phone)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var product = db.Products.Find(productId);
            if (product == null) return NotFound();

            var order = new Order()
            {
                ProductId = productId,
                UserId = userId.Value,
                Quantity = quantity,
                Address = address,
                Phone = phone,
                TotalPrice = product.Price * quantity,
                Status = "Pending"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            return RedirectToAction("MyOrders");
        }

        // USER Orders (Frontend) 

        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var orders = db.Orders
                .Include(o => o.Product)
                .Where(o => o.UserId == userId)
                .ToList();

            return View(orders);
        }

        // USER Cancel Order 

        public IActionResult Cancel(int id)
        {
            var order = db.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Cancelled";
            db.SaveChanges();

            return RedirectToAction("MyOrders");
        }


        //Contact Get
        public IActionResult Contact()
        {
            return View();
        }

        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(Contact c)
        {
            db.Contacts.Add(c);
            db.SaveChanges();

            ViewBag.msg = "Your message has been sent!";
            return View();
        }











        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
