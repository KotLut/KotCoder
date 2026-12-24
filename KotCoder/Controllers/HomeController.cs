using KotCoder.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>Показывает сводку библиотеки на главной странице.</summary>
    public class HomeController : Controller
    {
        private readonly HomeRepository _home;

        /// <summary>Подключает источник данных главной страницы.</summary>
        /// <param name="home">Репозиторий сводки.</param>
        public HomeController(HomeRepository home)
        {
            _home = home;
        }

        /// <summary>Запрашивает актуальные счётчики и рисунки.</summary>
        /// <returns>Главная страница с колодой.</returns>
        public IActionResult Index()
        {
            return View(_home.GetOverview());
        }
    }
}
