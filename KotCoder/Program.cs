using KotCoder.Data;
using KotCoder.Data.Repositories;

namespace KotCoder
{
    /// <summary>
    /// Настраивает и запускает веб-приложение KotCoder.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Регистрирует службы MVC и задаёт маршруты приложения.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<DatabaseConnectionFactory>();
            builder.Services.AddScoped<HomeRepository>();
            builder.Services.AddScoped<AuthorRepository>();
            builder.Services.AddScoped<AlbumRepository>();
            builder.Services.AddScoped<PictureRepository>();
            builder.Services.AddScoped<AlbumPictureRepository>();
            builder.Services.AddScoped<GiftRepository>();

            WebApplication app = builder.Build();
            DatabaseInitializer.Initialize(app.Services.GetRequiredService<DatabaseConnectionFactory>());

            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
