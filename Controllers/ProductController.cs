using Microsoft.AspNetCore.Mvc;
using WebProgramlama.Models;
using System.Linq;

namespace WebProgramlama.Controllers;

public class ProductController : Controller
{
    private readonly AppDbContext _db;

    // Dependency Injection ile veri tabanını içeri alıyoruz kanka
    public ProductController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Dashboard()
    {
        ViewBag.TotalProducts = _db.Products.Count();
        ViewBag.CriticalStock = _db.Products.Where(p => p.Stock <= 10).Count();
        ViewBag.TotalPrice = _db.Products.Sum(p => p.Price);
        return View();
    }

   // 1. ÜRÜN LİSTESİ GÜVENLİK KONTROLÜ
    public IActionResult Index()
    {
        // Oturum açılmamışsa listeyi gösterme, Giriş sayfasına fırlat!
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        var list = _db.Products.ToList();
        return View(list);
    }

    // 2. ÜRÜN EKLEME SAYFASI (GET) GÜVENLİK KONTROLÜ
    [HttpGet]
    public IActionResult Create()
    {
        // Oturum açılmamışsa formu gösterme!
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        return View();
    }

    // 3. ÜRÜN EKLEME İŞLEMİ (POST) GÜVENLİK KONTROLÜ
    [HttpPost]
    public IActionResult Create(Product product)
    {
        // Olur da biri dışarıdan post isteği atarsa diye yine koruyoruz
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        if (string.IsNullOrEmpty(product.ImageUrl))
        {
            product.ImageUrl = "https://images.unsplash.com/photo-1594322436404-5a0526db4d13?w=500&q=80"; 
        }
        
        _db.Products.Add(product);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    // 4. ÜRÜN DETAY GÜVENLİK KONTROLÜ
    public IActionResult Detail(int id)
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        var product = _db.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return RedirectToAction("Index");
        return View(product);
    }
[HttpGet]
    public IActionResult Edit(int id)
    {
        // Oturum açılmamışsa direkt Login'e fırlat
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        var product = _db.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return RedirectToAction("Index");
        
        return View(product);
    }

    // ÜRÜN DÜZENLEME İŞLEMİ (POST)
    [HttpPost]
    public IActionResult Edit(Product product)
    {
        if (HttpContext.Session.GetString("IsLoggedIn") != "true")
        {
            return RedirectToAction("Login");
        }

        var existingProduct = _db.Products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct != null)
        {
            // Bilgileri formdan gelenlerle güncelliyoruz kanka
            existingProduct.Name = product.Name;
            existingProduct.Category = product.Category;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.Description = product.Description;
            
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                existingProduct.ImageUrl = product.ImageUrl;
            }

            _db.SaveChanges(); // SQLite'a kalıcı olarak yaz
        }

        return RedirectToAction("Index");
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        // Gerçek kullanıcı kontrolü: Veri tabanında bu e-posta ve şifre var mı?
        var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

        if (user != null || (email == "admin@arel.edu.tr" && password == "1234"))
        {
            // Eğer varsayılan admin girdiyse ve DB'de yoksa bilgilerini ata
            string name = user != null ? user.Name : "Furkan S.";
            string age = user != null ? user.Age.ToString() : "20";
            string city = user != null ? user.City : "İstanbul";
            string gender = user != null ? user.Gender : "Erkek";
            string uEmail = user != null ? user.Email : "admin@arel.edu.tr";

            HttpContext.Session.SetString("UserName", name);
            HttpContext.Session.SetString("UserAge", age);
            HttpContext.Session.SetString("UserCity", city);
            HttpContext.Session.SetString("UserGender", gender);
            HttpContext.Session.SetString("UserEmail", uEmail);
            HttpContext.Session.SetString("IsLoggedIn", "true");
            
            return RedirectToAction("Dashboard");
        }

        ViewBag.Error = "E-posta veya şifre hatalı kanka!";
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string name, int age, string city, string gender, string email, string password)
    {
        // Yeni kullanıcıyı gerçek veri tabanına kaydediyoruz kanka
        var newUser = new User
        {
            Name = name,
            Age = age,
            City = city,
            Gender = gender,
            Email = email,
            Password = password
        };

        _db.Users.Add(newUser);
        _db.SaveChanges(); // Veri tabanına kalıcı olarak yazıldı!

        return RedirectToAction("Login");
    }

    public IActionResult Profile()
    {
        var isLoggedIn = HttpContext.Session.GetString("IsLoggedIn");

        if (isLoggedIn == "true")
        {
            ViewBag.IsLoggedIn = true;
            ViewBag.Name = HttpContext.Session.GetString("UserName");
            ViewBag.Age = HttpContext.Session.GetString("UserAge");
            ViewBag.City = HttpContext.Session.GetString("UserCity");
            ViewBag.Gender = HttpContext.Session.GetString("UserGender");
            ViewBag.Email = HttpContext.Session.GetString("UserEmail");
        }
        else
        {
            ViewBag.IsLoggedIn = false;
        }

        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Dashboard");
    }
}