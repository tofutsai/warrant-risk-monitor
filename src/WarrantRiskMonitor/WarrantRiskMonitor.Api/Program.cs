
using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.Api.Models.EF.DataAccess;
using WarrantRiskMonitor.Api.Services;
using WarrantRiskMonitor.Api.Services.Interfaces;

namespace WarrantRiskMonitor.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            // Db³s½u
            builder.Services.AddDbContext<WarrantDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Services ª`¤J
            builder.Services.AddScoped<IHedgingService, HedgingService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
