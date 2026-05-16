using _2230673Mesa_Mohloane_MVC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// DISABLE BROWSER LINK 
AppContext.SetSwitch("Microsoft.AspNetCore.Hosting.BrowserLinkEnabled", false);

// Add logging for debugging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ========== API INTEGRATION STARTING HERE ==========

builder.Services.AddControllersWithViews();

// ===== API SERVICE REGISTRATION =====
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7204");
    client.Timeout = TimeSpan.FromMinutes(5);
});

// ========== ADD SESSION SUPPORT ==========
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// ========== AUTHENTICATION CONFIGURATION ==========
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Token/Login";           //  /Auth/Login to /Token/Login
        options.LogoutPath = "/Token/Logout";         //  /Home/Index to /Token/Logout
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.Name = ".MesaMohloane.Auth";
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ========== MIDDLEWARE ORDER ==========
// IMPORTANT: Session must come before Authentication Orders Matters 
app.UseSession();           // Session middleware
app.UseAuthentication();    // Authentication
app.UseAuthorization();     //  Authorization

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();