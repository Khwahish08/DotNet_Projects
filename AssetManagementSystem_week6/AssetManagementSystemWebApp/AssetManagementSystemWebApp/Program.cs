using AssetManagementSystemWebApp.Services.Implementations;
using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagmentSystemWebApp.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287/api/");
});

builder.Services.AddHttpClient<IAssetApiService, AssetApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287/api/");
});

builder.Services.AddHttpClient<IRequestApiService, RequestApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287/api/");
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddSession();

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
    });

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
