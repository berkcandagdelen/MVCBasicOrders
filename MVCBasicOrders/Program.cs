var builder = WebApplication.CreateBuilder(args);

// MVC servislerini ekle
builder.Services.AddControllersWithViews();

var app = builder.Build();

// wwwroot içindeki statik dosyalar (css, js vs.)
app.UseStaticFiles();

// Routing
app.UseRouting();

// Varsayýlan rota: / => Home/Index (biz CustomerOrders kullanacaðýz)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CustomerOrders}/{action=Index}/{id?}"
);


app.Run();

/*
 Açýklama:
 - Controller: iþ mantýðýný yazdýðýmýz sýnýf.
 - Action: controller içindeki metod.
 - Model: veri sýnýflarý.
 - View: .cshtml dosyalarý (UI).
 - wwwroot: css/js/image dosyalarý.
*/
