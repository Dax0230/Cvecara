using Cvecara.BLL.Servisi;
using Cvecara.DAL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Baza (DAL): connection string je u appsettings.json
builder.Services.AddDbContext<CvecaraKontekst>(opcije =>
    opcije.UseSqlServer(builder.Configuration.GetConnectionString("CvecaraDb")));

// Servisi (BLL)
builder.Services.AddScoped<KategorijaServis>();
builder.Services.AddScoped<ProizvodServis>();
builder.Services.AddScoped<KorisnikServis>();
builder.Services.AddScoped<PorudzbinaServis>();

// Prijava preko kolačića (cookie)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opcije =>
    {
        opcije.LoginPath = "/Nalog/Prijava";
        opcije.AccessDeniedPath = "/Nalog/ZabranjenPristup";
    });

builder.Services.AddSession(); // sesija čuva korpu
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Pocetna/Greska");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Adrese su oblika /Kontroler/Akcija/id, npr. /Proizvodi/Detalji/3
app.MapControllerRoute("default", "{controller=Pocetna}/{action=Index}/{id?}");

app.Run();
