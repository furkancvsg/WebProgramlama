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

// VERİ TABANINI VE VARSAYILAN ÜRÜNLERİ OTOMATİK OLUŞTURMA ALANI
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Veri tabanı yoksa otomatik oluşturur

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Kablosuz Kulaklık", Category = "Teknoloji", Price = 1200, Stock = 50, Description = "Aktif gürültü engelleyici bluetooth kulaklık.", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80" },
            new Product { Name = "Oyuncu Mouse", Category = "Teknoloji", Price = 850, Stock = 5, Description = "16000 DPI, RGB aydınlatmalı ergonomik mouse.", ImageUrl = "https://images.unsplash.com/photo-1615663245857-ac93bb7c39e7?w=500&q=80" },
            new Product { Name = "Mekanik Klavye", Category = "Teknoloji", Price = 2450, Stock = 12, Description = "Blue switch, şık RGB modlarına sahip oyuncu klavyesi.", ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=500&q=80" }
        );
        db.SaveChanges();
    }
}

app.Run();