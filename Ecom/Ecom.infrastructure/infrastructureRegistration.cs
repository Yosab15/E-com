using Ecom.core.Interfaces;
using Ecom.core.Services;
using Ecom.infrastructure.Data;
using Ecom.infrastructure.Repositries;
using Ecom.infrastructure.Repositries.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using StackExchange.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Ecom.core.Entites;
using Microsoft.AspNetCore.Identity;

namespace Ecom.infrastructure
{
    public static class infrastructureRegistration
    {
        public static IServiceCollection infrastructureConfigration(this IServiceCollection services , IConfiguration Configuration)
        {
            //services.AddTransient=> ببعت بس مش بحفظ يعني لو محتاج اميل بس وكده 
            //services.AddScoped => حفظ مؤقت
            //services.AddSingleton => شغال علي طول 


            services.AddScoped(typeof(IGenericRepositry<>),typeof(GenericRepositry<>));

            //services.AddScoped<ICategoryRepositry, CategoryRepositry>();
            //services.AddScoped<IProductReposiry, ProductReposiry>();
            //services.AddScoped<IPhotoRepositry, PhotoRepositry>();

            // apply unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //register email sender
            services.AddScoped<IEmailService, EmailService>();

            //register IOrder Service 
            services.AddScoped<IOrderService, OrderService>();

            //register token
            services.AddScoped<IGenerateToken, GenerateToken>();


            //register payment service 
            //services.AddScoped<IPaymentService,PaymentService>();


            //apply Redis Connectoon



            //services.AddSingleton<IConnectionMultiplexer>(i =>
            //{
            //    var config = ConfigurationOptions.Parse(Configuration.GetConnectionString("redis"));
            //    return ConnectionMultiplexer.Connect(config);
            //});





            services.AddSingleton<IImageManagementService, ImageManagementService>();
            
            // Register IFileProvider for ImageManagementService
            services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));

            // apply DBcontext
            services.AddDbContext<AppDbContext>(op =>
            {
                op.UseSqlServer(Configuration.GetConnectionString("EcomDatabase"));
            });



            services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();
            services.AddAuthentication(op =>
            {

                    op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;


            }).AddCookie(o =>
            {
                o.Cookie.Name = "token";
                o.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                 };


            }).AddJwtBearer(op =>
            {

                op.RequireHttpsMetadata=false;
                op.SaveToken=true;
                op.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Token:Secret"])),
                    ValidateIssuer = true,
                    ValidIssuer = Configuration["Token:Issure"],
                    ValidateAudience=false,
                    ClockSkew=TimeSpan.Zero,
                    
                };
                op.Events = new JwtBearerEvents() { 
                    
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["token"]; //  ببعت لل كوكي
                        return Task.CompletedTask;
                    }
                
                };

            });

            return services;
        }
    }
}
