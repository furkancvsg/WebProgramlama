using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using WebProgramlama.Models;

namespace WebProgramlama.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;

        public ProductController(AppDbContext db)
        {
            _db = db;
        }

        // =================================================================
        // 📊 1. DASHBOARD: FİNANSAL VE OPERASYONEL ÖZET
        // =================================================================
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var products = _db.Products.ToList();

            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalStockSum = products.Sum(p => p.Stock); 
            ViewBag.TotalInventoryValue = products.Sum(p => p.PurchasePrice * p.Stock);
            ViewBag.CriticalStock = products.Count(p => p.Stock <= 5);

            return View();
        }

        // =================================================================
        // 📋 2. INDEX: TÜM MALİYET DETAYLARININ LİSTELENDİĞİ TABLO
        // =================================================================
       public IActionResult Index()
{
    // KANKA GÜVENLİK GÜNCELLEMESİ: Giriş yapılmadıysa listeyi gösterme, Login'e yönlendir!
    if (HttpContext.Session.GetString("IsLoggedIn") != "true")
    {
        return RedirectToAction("Login");
    }

    var products = _db.Products.ToList();
    return View(products);
}
        // =================================================================
        // 🔍 3. DETAIL: ÜRÜN DETAY PORTALI
        // =================================================================
        public IActionResult Detail(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return RedirectToAction("Index");
            
            return View(product);
        }

        // =================================================================
        // 🔑 4. GİRİŞ YAP (LOGIN) SAYFA KÖPRÜLERİ
        // =================================================================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            
            if (user != null)
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", user.Email); 
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index");
            }

            ViewBag.Error = "E-posta veya şifre hatalı kanka!";
            return View();
        }

        // =================================================================
        // 📝 5. KAYIT OL (REGISTER) SAYFA KÖPRÜLERİ
        // =================================================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _db.Users.Add(user);
                _db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // =================================================================
        // 🚪 6. ÇIKIŞ YAP (LOGOUT)
        // =================================================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // =================================================================
        // ➕ 7. CREATE: YENİ MALİYETLİ ÜRÜN GİRİŞİ
        // =================================================================
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true") return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true") return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                _db.Products.Add(product);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // =================================================================
        // ✏️ 8. EDIT: ENVANTER VE MALİYET GÜNCELLEME
        // =================================================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true") return RedirectToAction("Login");

            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return RedirectToAction("Index");
            
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true") return RedirectToAction("Login");

            var existingProduct = _db.Products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Category = product.Category;
                existingProduct.Description = product.Description;
                existingProduct.ImageUrl = product.ImageUrl;
                existingProduct.Stock = product.Stock;
                existingProduct.PurchasePrice = product.PurchasePrice;
                existingProduct.CargoFee = product.CargoFee;
                existingProduct.TaxRate = product.TaxRate;
                existingProduct.CommissionRate = product.CommissionRate;

                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // =================================================================
        // ❌ 9. DELETE: ENVANTERDEN ÜRÜN SİLME
        // =================================================================
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true") return RedirectToAction("Login");

            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // =================================================================
        // 👤 10. PROFILE: PROFİL & AYARLAR SAYFASI
        // =================================================================
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                ViewBag.IsLoggedIn = false;
                return View();
            }

            var email = HttpContext.Session.GetString("UserEmail");
            var user = _db.Users.FirstOrDefault(u => u.Email == email);

            if (user != null)
            {
                ViewBag.IsLoggedIn = true;
                ViewBag.Name = user.Name;
                ViewBag.Age = user.Age;
                ViewBag.City = user.City;
                ViewBag.Gender = user.Gender;
                ViewBag.Email = user.Email;
            }
            else
            {
                ViewBag.IsLoggedIn = false;
            }

            return View();
        }

        // =================================================================
        // ℹ️ 11. ABOUT: HAKKIMIZDA SAYFASI
        // =================================================================
        public IActionResult About()
        {
            return View();
        }
    }
}