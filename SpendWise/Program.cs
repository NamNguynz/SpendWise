using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SpendWise.Backend.Models.Entities;
using SpendWise.Backend.Repos;
using SpendWise.Backend.Services;
using SpendWise.Components;
using SpendWise.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Thêm Database Context
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Thêm dịch vụ xác thực
builder.Services.AddIdentity<AppUserEntity, IdentityRole>(o =>
    {
        // Password requirements
        o.Password.RequiredLength = 8;                  // Độ dài tối thiểu
        o.Password.RequireDigit = false;                // Yêu cầu số
        o.Password.RequireUppercase = false;            // Yêu cầu chữ hoa
        o.Password.RequireLowercase = false;            // Yêu cầu chữ thường
        o.Password.RequireNonAlphanumeric = false;      // Yêu cầu ký tự đặc biệt

        // Email confirmation
        o.SignIn.RequireConfirmedEmail = false;         // Bắt xác minh email

        // Lockout settings
        o.Lockout.MaxFailedAccessAttempts = 10;         // Khóa sau 10 lần sai
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);     // Khóa 5 phút
    }).AddEntityFrameworkStores<AppDBContext>().AddDefaultTokenProviders().AddErrorDescriber<VietnameseIdentityErrorDescriber>();

// Thêm dịch vụ cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();

builder.Services.AddControllers();

builder.Services.AddCascadingAuthenticationState();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
