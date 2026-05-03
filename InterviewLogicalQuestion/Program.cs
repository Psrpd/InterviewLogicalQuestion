using FluentValidation;
using FluentValidation.AspNetCore;
using InterviewLogicalQuestion.Data;
using InterviewLogicalQuestion.Repositories.Implementations;
using InterviewLogicalQuestion.Repositories.Interfaces;
using InterviewLogicalQuestion.Services.Implementations;
using InterviewLogicalQuestion.Services.Interfaces;
using InterviewLogicalQuestion.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.IO.Compression;

namespace InterviewLogicalQuestion
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // -------------------- LOGGING --------------------

            // -------------------- SERVICES --------------------
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // -------------------- SWAGGER --------------------


            // -------------------- CORS --------------------
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactDev", policy =>
                {
                    policy.WithOrigins("http://localhost:5173")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });
            //        builder.Services.AddControllers()
            //.AddFluentValidation(fv =>
            //    fv.RegisterValidatorsFromAssemblyContaining<EmpDtoValidator>());

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<EmpDtoValidator>();
            // -------------------- DATABASE --------------------
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // -------------------- APPLICATION SERVICES --------------------
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            // Repository pattern registrations
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // ---------------- API VERSIONING ----------------
            builder.Services.AddApiVersioning(options =>
            {
                //options.AssumeDefaultVersionWhenUnspecified = true;
                //options.DefaultApiVersion = new ApiVersion(1, 0);
                //options.ReportApiVersions = true;

                //// URL versioning → /api/v1/employee
                //options.ApiVersionReader = new UrlSegmentApiVersionReader();

                options.ApiVersionReader = ApiVersionReader.Combine(
    new UrlSegmentApiVersionReader(),
    new QueryStringApiVersionReader("version")
);
            });
            // -------------------- JWT AUTH --------------------


            // -------------------- COMPRESSION --------------------
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
                options.Providers.Add<BrotliCompressionProvider>();
            });

            builder.Services.Configure<GzipCompressionProviderOptions>(o =>
                o.Level = CompressionLevel.Fastest);

            builder.Services.Configure<BrotliCompressionProviderOptions>(o =>
                o.Level = CompressionLevel.Fastest);

            var app = builder.Build();

            // -------------------- PIPELINE --------------------

            // Swagger (only in Dev - best practice)


            app.UseResponseCompression();

            app.UseCors("AllowReactDev");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
