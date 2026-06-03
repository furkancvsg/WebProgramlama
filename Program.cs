using Microsoft.EntityFrameworkCore;
using WebProgramlama.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC servislerini ekliyoruz
builder.Services.AddControllersWithViews();

// Session (Oturum) servisini aktif ediyoruz
builder.Services.AddSession();

// SQLite bağlantı ayarı kanka. Proje klasöründe "proje.db" dosyasını açar
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=proje.db"));

var app = builder.Build();

// Geliştirme ortamı ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Session'ı kullanıma açıyoruz
app.UseSession();

// İlk açılış rotasını bizim Dashboard yapıyoruz
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Dashboard}/{id?}");

// VERI TABANINI VE VARSAYILAN ÜRÜNLERİ OTOMATİK OLUŞTURMA ALANI
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Veri tabanı yoksa otomatik oluşturur

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product 
            { 
                Name = "Osmanlı Taşlı Kahve Seti", 
                Category = "Mutfak Eşyası", 
                Description = "Özel işlemeli set", 
                ImageUrl = "https://cdn03.ciceksepeti.com/cicek/kcm36644837-1/L/tas-islemeli-luks-turk-kahvesi-seti-bakir-cezveli-ahsap-kutulu-kcm36644837-580d07d7-1956-4882-b4d6-cd97cf3ab5e4.jpeg", 
                Stock = 50,
                PurchasePrice = 600.00m,
                CargoFee = 100.00m,
                TaxRate = 20.00m,
                CommissionRate = 15.00m
            },
            new Product
            { 
                Name = "Osmanlı Zırhlı Kahve Seti", 
                Category = "Mutfak Eşyası", 
                Description = "Özel işlemeli set", 
                ImageUrl = "https://cdn03.ciceksepeti.com/cicek/kcm45107064-1/L/ozel-ahsap-kutusunda-2-li-nostaljik-bakir-renk-turk-kahvesi-ve-cezve-takimi-kcm45107064-f483d62b-2e8e-4aec-8323-84eb4f4ca26b.jpeg", 
                Stock = 5,
                PurchasePrice = 370.00m,
                CargoFee = 100.00m,
                TaxRate = 20.00m,
                CommissionRate = 15.00m
            },
            new Product
            { 
                Name = "Osmanlı Geleneksel Kahve Seti", 
                Category = "Mutfak Eşyası", 
                Description = "Özel işlemeli set", 
                ImageUrl = "https://cdn03.ciceksepeti.com/cicek/kcm7790785-1/XL/luks-turk-kahvesi-seti-2-fincanli-bakir-cezveli-desenli-porselen-takim-kcm7790785-0f179a66-bfe3-4034-9563-5ea9cca87982.jpeg", 
                Stock = 20,
                PurchasePrice = 400.00m,
                CargoFee = 100.00m,
                TaxRate = 20.00m,
                CommissionRate = 15.00m
            }
        );
        db.SaveChanges();
    }
}

app.Run();