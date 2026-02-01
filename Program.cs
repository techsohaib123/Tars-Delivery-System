using Eproject.Data;
using Microsoft.EntityFrameworkCore;

namespace Eproject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //database
            builder.Services.AddDbContext<TarsContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));
            //session service
            builder.Services.AddSingleton<IHttpContextAccessor,HttpContextAccessor>();
            //cache
            builder.Services.AddDistributedMemoryCache();
            //session destroy timing
            builder.Services.AddSession();
            var app = builder.Build();
            //session call
            app.UseSession();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
