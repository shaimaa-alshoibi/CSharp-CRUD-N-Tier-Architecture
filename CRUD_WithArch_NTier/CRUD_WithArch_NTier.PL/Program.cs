using CRUD_WithArch_NTier.BLL.Interfaces;
using CRUD_WithArch_NTier.BLL.Services;
using CRUD_WithArch_NTier.DAL.Context;
using CRUD_WithArch_NTier.DAL.Repositories.Implementation;
using CRUD_WithArch_NTier.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRUD_WithArch_NTier.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
            )
        );
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Customer/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Customer}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
