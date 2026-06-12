using Individual_project_3_EL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1. Pievieno kontrolierus un skatus (MVC)
builder.Services.AddControllersWithViews();

// 2. DATU BĀZES REĢISTRĀCIJA (Izmanto SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. COOKIE AUTORIZĀCIJAS SERVISU REĢISTRĀCIJA
// Šis nodrošina, ka sistēma prot nolasīt lietotāja sesiju un novirzīt uz Login skatu, ja nav autorizējies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login"; // Skats, uz kuru pārmetīs neautorizētus lietotājus
        options.AccessDeniedPath = "/Auth/AccessDenied"; // Ja lietotāja loma neatbilst piekļuvei
    });

var app = builder.Build();

// Konfigurē HTTP pieprasījumu konveijeru (Pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.MapStaticAssets();

app.UseRouting();

// Svarīga secība drošībai: Autentifikācijai (kas tu esi) OBLIGĀTI jābūt pirms Autorizācijas (ko tev ļauts darīt)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();