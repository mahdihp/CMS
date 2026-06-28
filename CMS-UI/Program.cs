using Data.Context;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CMS_UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    var configuration = context.Configuration;

                    var connectionString = configuration["MongoDb:ConnectionString"];
                    var databaseName = configuration["MongoDb:DatabaseName"];

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseMongoDB(connectionString!, databaseName!);
                    });

                    services.AddScoped<IUserRepository, UserRepository>();

                    services.AddTransient<Form1>();
                })
                .Build();

            Application.Run(host.Services.GetRequiredService<Form1>());
        }
    }
}