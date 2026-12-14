using IrrigationScada.Web.Data;
using IrrigationScada.Web.Notifications;
using IrrigationScada.Web.Security;
using IrrigationScada.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// База даних SQL Server LocalDB + ASP.NET Core Identity (Individual Accounts)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ЛР №10: політика паролів і блокування облікового запису
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    // Вимоги до пароля
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;

    // Блокування: 3 невдалі спроби -> 5 хвилин
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()   // ЛР №11: ролі (AspNetRoles, AspNetUserRoles) + RoleManager
.AddEntityFrameworkStores<ApplicationDbContext>();

// ЛР №11: раз на хвилину порівнювати SecurityStamp у cookie з базою,
// щоб зміна ролі набувала чинності без повторного входу
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});

// ЛР №10: cookie сеансу оператора
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "IrrigationScada.Auth";
    options.Cookie.HttpOnly = true;                    // JavaScript не може прочитати cookie
    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    options.SlidingExpiration = true;                  // активність користувача продовжує сеанс
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// SCADA-сервіси: кеш оперативних значень, конфігурація мнемосхеми, MQTT-підписник
builder.Services.AddSingleton<LiveValuesCache>();
builder.Services.AddSingleton<ActuatorStateCache>();   // ЛР №12
builder.Services.AddSingleton<SchemeConfigService>();

// ЛР №13: канали сповіщень і серверна перевірка порогів
builder.Services.Configure<TelegramOptions>(builder.Configuration.GetSection("Telegram"));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<INotificationChannel, TelegramChannel>();
builder.Services.AddSingleton<INotificationChannel, LogChannel>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<AlarmMonitor>();
builder.Services.AddHostedService<MqttListenerService>();

builder.Services.AddControllersWithViews();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.RazorPages.RazorPagesOptions>(options =>
{
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Login");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Register");
});

// ЛР №9: авторизація. «Закрито за замовчуванням» — кінцеві точки без власних правил
// доступу вимагають автентифікованого користувача; іменована політика для збереження показань.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // ЛР №11: матриця прав доступу -> політики
    options.AddPolicy("CanSaveReadings", policy =>
    {
        policy.RequireRole(AppRoles.Operator, AppRoles.Technician, AppRoles.Admin);
    });

    options.AddPolicy("CanConfigure", policy =>
    {
        policy.RequireRole(AppRoles.Technician, AppRoles.Admin);
    });
});

var app = builder.Build();

// ЛР №11: ролі та перший адміністратор створюються під час запуску
using (IServiceScope scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // хто звернувся (cookie Identity)
app.UseAuthorization();  // чи має він доступ до дії

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
