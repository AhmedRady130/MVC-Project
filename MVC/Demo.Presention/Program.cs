using Demo.BussinessLogic.Profiles;
using Demo.BussinessLogic.Services.Classes;
using Demo.BussinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Context;
using Demo.DataAccess.Model.IdentityModel;
using Demo.DataAccess.Repostries.Classes;
using Demo.DataAccess.Repostries.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presention
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region Add services yo containr
            builder.Services.AddControllersWithViews();
            //builder.Services.AddScoped<ApplicationDbContext>();   // register 
            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                }
                );
            builder.Services.AddScoped<DepartmentRepoitory>();
            builder.Services.AddScoped<IDepartmentRepoitory,DepartmentRepoitory>();
            builder.Services.AddScoped<IDepartmentService,DepartmentService>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfiles()));
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddIdentity<ApplicationUser,IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>().
                AddDefaultTokenProviders();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            #endregion
            var app = builder.Build();
            #region Configure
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
                pattern: "{controller=Account}/{action=Register}/{id?}"); 
            #endregion
            app.Run();
        }
    }
}
