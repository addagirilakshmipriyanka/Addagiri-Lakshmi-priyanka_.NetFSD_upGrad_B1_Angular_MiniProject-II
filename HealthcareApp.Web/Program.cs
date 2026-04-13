using HealthcareApp.BLL;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.BLL.Services;
using HealthcareApp.BLL.Validation;
using HealthcareApp.BLL.Validation;
using HealthcareApp.DAL;
using Microsoft.EntityFrameworkCore;
namespace HealthcareApp.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create builder
            var builder = WebApplication.CreateBuilder(args);

            // =======================
            // Add DbContext (EF Core)
            // =======================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
          
            // Add BLL services
            builder.Services.AddScoped<IPatientService, PatientService>();

            // Add DAL repositories
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<AppointmentValidator>();
            builder.Services.AddScoped<PatientValidator>();
            builder.Services.AddScoped<DoctorValidator>();


            builder.Services.AddControllersWithViews();

            // Build the app
            var app = builder.Build();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts(); 
            }

            app.UseHttpsRedirection(); 
            app.UseStaticFiles();

            app.UseRouting(); // Routing middleware
            app.UseAuthorization(); // Authorization middleware

            // =======================
            // Default route
            // =======================
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"); // Default controller = Appointment

            // Run the app
            app.Run();
        }
    }
}