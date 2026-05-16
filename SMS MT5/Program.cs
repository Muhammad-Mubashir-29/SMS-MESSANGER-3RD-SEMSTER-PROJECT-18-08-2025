using Microsoft.EntityFrameworkCore;
using SMS_MT5.Models;
using SMS_MT5.Data;

namespace SMS_MT5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Add MVC + Razor Views 
            builder.Services.AddControllersWithViews();

            // 2. Register ApplicationDbContext (single DbContext for whole project)
            var con = builder.Configuration.GetConnectionString("conn");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(con));

            // 3. Register IHttpContextAccessor (needed to inject HttpContext anywhere)
            builder.Services.AddHttpContextAccessor();

            // 4. Add Session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseAuthorization();

            // 7. Custom route for Activation system
            app.MapControllerRoute(
                name: "activation",
                pattern: "Activation/{action=Index}/{id?}",
                defaults: new { controller = "Services" }
            );

            // 8. Default Route → Login if not logged in
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Identity}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
