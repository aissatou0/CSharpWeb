using Data;
using Services;   //  <<< AJOUT OBLIGATOIRE

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GesEmpDbContext>();

// Injection du service Département
builder.Services.AddScoped<IDepartementService, DepartementService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

//app.MapStaticAssets();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Departement}/{action=Index}");
    //.WithStaticAssets();

app.Run();
