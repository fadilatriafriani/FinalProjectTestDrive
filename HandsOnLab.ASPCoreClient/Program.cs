using HandsOnLab.ASPCoreClient.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register your service dependencies
builder.Services.AddHttpClient<IDealerService, DealerService>();
builder.Services.AddHttpClient<ICarService, CarService>();
builder.Services.AddHttpClient<IVisitorService, VisitorService>();
builder.Services.AddHttpClient<ITestDriveService, TestDriveService>();
builder.Services.AddHttpClient<IDealerCarService, DealerCarService>();
builder.Services.AddHttpClient<IAccount, AccountService>();

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Jangan comment UseStaticFiles kalau kamu butuh load css/js/gambar
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Accounts}/{action=Login}/{id?}");

app.Run();
