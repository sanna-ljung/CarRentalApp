using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using UthyrningsApp5.Models;
using UthyrningsApp5.Data;

namespace UthyrningsApp5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services
                //Standard autentiseringsschema
                 .AddAuthentication(options =>
                  {
                      options.DefaultScheme = "CustomerScheme";
                      options.DefaultChallengeScheme = "CustomerScheme";
                  })
                 .AddCookie("CustomerScheme", options =>
                  {
                      options.LoginPath = "/Account/Login";
                      options.AccessDeniedPath = "/Account/Denied";
                      options.ExpireTimeSpan = TimeSpan.FromDays(7);
                  })
                 // Admin autentiseringsschema
                 .AddCookie("AdminScheme", options =>
                    {
                        options.LoginPath = "/Admin/Login";
                        options.Cookie.Name = "AdminAuth";
                        options.ExpireTimeSpan = TimeSpan.FromHours(2);
                    });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireAuthenticatedUser()
                          .AddAuthenticationSchemes("AdminScheme") //kräver inloggning med AdminScheme
                          .RequireClaim("IsAdmin", "true"));
                options.AddPolicy("CustomerOnly", policy =>
                    policy.RequireAuthenticatedUser()
                          .AddAuthenticationSchemes("CustomerScheme"));
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<Data.ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Registrera repositories för DI
            // Varje HTTPrequest får en ny instans av GenericRepository<T> (scope)
            builder.Services.AddScoped(typeof(UthyrningsApp5.Data.Repositories.IRepository<>), 
                typeof(UthyrningsApp5.Data.Repositories.GenericRepository<>));

            var app = builder.Build();

            //skapar admin
            using (var scope = app.Services.CreateScope())
            {
                var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                ctx.Database.Migrate();

                if (!ctx.Admins.Any()) //standard admin skapas om ingen finns
                {
                    var admin = new Admin
                    {
                        FirstName = "Admin",
                        LastName = "Adminsson",
                        Email = "admin@exempel.com",
                        Password = "lösenord123"
                    };
                    ctx.Admins.Add(admin);
                    ctx.SaveChanges();
                }
            }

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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapControllerRoute(
                name: "admin",
                pattern: "admin/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}