using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pizza_App.Models;

namespace Pizza_App.Controllers
{
    public class AdminController : Controller
    {
        public readonly Models.ApplicationDbContext db;
        private readonly IWebHostEnvironment env;
        public AdminController(Models.ApplicationDbContext _db, IWebHostEnvironment env)
        {
            db = _db;
            this.env = env;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("Index", "Home");
            }
            // Summary counts
            var totalUsers = db.Users.Count();
            var totalProducts = db.Products.Count();
            var totalOrders = db.Orders.Count();
            var pendingOrders = db.Orders.Count(o => o.Status == "Pending");

            // Orders per Product for bar chart
            var ordersPerProduct = db.Orders
                .GroupBy(o => o.Product.Name)
                .Select(g => new { ProductName = g.Key, Count = g.Count() })
                .ToList();

            // Orders status for pie chart
            var approvedOrders = db.Orders.Count(o => o.Status == "Approved");
            var declinedOrders = db.Orders.Count(o => o.Status == "Declined");

            // Pass to ViewBag
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.PendingOrders = pendingOrders;

            ViewBag.OrdersPerProductNames = ordersPerProduct.Select(x => x.ProductName).ToArray();
            ViewBag.OrdersPerProductCount = ordersPerProduct.Select(x => x.Count).ToArray();

            ViewBag.PiePending = pendingOrders;
            ViewBag.PieApproved = approvedOrders;
            ViewBag.PieDeclined = declinedOrders;

            return View();
        }






        //Users Get
        public async Task<IActionResult>Users()
        {
            var User = await db.Users.ToListAsync();
            return View(User);
            //return View();   // page show karega
        }


        //Users delete
        public IActionResult Delete_User(int id)
        {
            var User = db.Users.Find(id);
            if (User != null)
            {
                //return NotFound();
                db.Users.Remove(User);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(Users));
        }


        public async Task<IActionResult> View_Add()
        {
            var list = await db.Products.ToListAsync();
            return View(list);
        }


        // ADD GET
        public IActionResult Add()
        {
            return View();
        }

        // ADD POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product model, IFormFile imageFile)
        {
            if (imageFile != null)
            {
                string folder = Path.Combine(env.WebRootPath, "products");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                model.ImageUrl = "/products/" + fileName;
            }

            db.Products.Add(model);
            db.SaveChanges();

            return RedirectToAction(nameof(View_Add));
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                // delete image
                var imgPath = env.WebRootPath + product.ImageUrl;
                if (System.IO.File.Exists(imgPath))
                    System.IO.File.Delete(imgPath);

                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(View_Add));
        }


        //Edit Get
        public IActionResult Edit(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        //Edit Product Post
        [HttpPost]
        public IActionResult Edit(Product model, IFormFile newImage)
        {
            var product = db.Products.Find(model.Id);

            if (product == null)
                return NotFound();

            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;

            // IMAGE UPDATE
            if (newImage != null)
            {
                string folder = Path.Combine(env.WebRootPath, "products");

                // Delete old image
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldImagePath = Path.Combine(env.WebRootPath, product.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(newImage.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    newImage.CopyTo(stream);
                }

                product.ImageUrl = "/products/" + fileName;
            }

            db.SaveChanges();
            return RedirectToAction(nameof(View_Add));
        }


        //AllOrders
        public IActionResult AllOrders()
        {
            var orders = db.Orders
                            .Include(o => o.Product)
                            .Include(o => o.User)
                            .ToList();

            return View(orders);
        }

        //  ADMIN APPROVE 

        public IActionResult Approve(int id)
        {
            var order = db.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Approved";
            db.SaveChanges();

            return RedirectToAction("AllOrders");
        }

        //  ADMIN DECLINE 

        public IActionResult Decline(int id)
        {
            var order = db.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Declined";
            db.SaveChanges();

            return RedirectToAction("AllOrders");
        }

        //  ADMIN DELETE 

        public IActionResult Delete_Or(int id)
        {
            var order = db.Orders.Find(id);

            if (order != null)
            {
                db.Orders.Remove(order);
                db.SaveChanges();
            }

            return RedirectToAction("AllOrders");
        }



        //Contact messages 
        public IActionResult Messages()
        {
            var msgs = db.Contacts.OrderByDescending(x => x.SentDate).ToList();
            return View(msgs);
        }

        public IActionResult DeleteMessage(int id)
        {
            var msg = db.Contacts.Find(id);
            db.Contacts.Remove(msg);
            db.SaveChanges();

            return RedirectToAction("Messages");
        }

    }

}
