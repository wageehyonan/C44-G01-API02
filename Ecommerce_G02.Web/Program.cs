
using Ecommerce_G02.Abstractions.IServices;
using Ecommerce_G02.Domain.Contacts.IUOW;
using Ecommerce_G02.Domain.Contacts.Seed;
using Ecommerce_G02.Presistence.Contexts;
using Ecommerce_G02.Presistence.Seed;
using Ecommerce_G02.Presistence.UOW;
using Ecommerce_G02.Services.MappingProfiles;
using Ecommerce_G02.Services.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Ecommerce_G02.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<StoreDBContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConnection"));
            }

            );

            builder.Services.AddScoped<IDataSeed,DataSeed>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IManagerServices,ManagerServices>();
            builder.Services.AddAutoMapper(p => p.AddProfile(new ProjectProfile()));
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();
            /// To Active Service Manul without dependancy injection
            var scoped=app.Services.CreateScope();
           var ObjectDataSeeding=scoped.ServiceProvider.GetRequiredService<IDataSeed>();
            ObjectDataSeeding.DataSeedingAsync();
            ////////////////////////// 

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
