using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>
    /// Обрабатывает запросы к разделу «Библиотека».
    /// </summary>
    public class PicturesController : Controller
    {
        /// <summary>
        /// Открывает библиотеку ASCII-рисунков.
        /// </summary>
        /// <returns>Представление раздела «Библиотека».</returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
