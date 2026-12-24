using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>
    /// Обрабатывает запросы к разделу «Главная».
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Открывает главную страницу.
        /// </summary>
        /// <returns>Представление раздела «Главная».</returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
