using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>Обрабатывает запросы раздела «Авторы».</summary>
    [AutoValidateAntiforgeryToken]
    public class AuthorsController : Controller
    {
        private readonly AuthorRepository _authors;

        /// <summary>Подключает хранилище авторов.</summary>
        /// <param name="authors">Репозиторий авторов.</param>
        public AuthorsController(AuthorRepository authors)
        {
            _authors = authors;
        }

        /// <summary>Показывает всех авторов.</summary>
        /// <returns>Страница со списком авторов.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            List<Author> authors = _authors.GetAll()
                .OrderBy(author => author.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            return View(authors);
        }

        /// <summary>Открывает пустую форму автора.</summary>
        /// <returns>Форма добавления.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new AuthorFormViewModel());
        }

        /// <summary>Проверяет данные и добавляет автора.</summary>
        /// <param name="form">Поля формы.</param>
        /// <returns>Форма с ошибками или переход к списку.</returns>
        [HttpPost]
        public IActionResult Create(AuthorFormViewModel form)
        {
            if (!ModelState.IsValid || form.Name == null)
            {
                return View("Form", form);
            }

            _authors.Create(form.Name, form.Description);
            TempData["Message"] = "Автор добавлен.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Заполняет форму текущими данными автора.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <returns>Форма редактирования или ответ 404.</returns>
        [HttpGet]
        public IActionResult Edit([FromRoute] long id)
        {
            Author? author = _authors.Find(id);
            if (author == null)
            {
                return NotFound();
            }

            AuthorFormViewModel form = new AuthorFormViewModel();
            form.Name = author.Name;
            form.Description = author.Description;
            return View("Form", form);
        }

        /// <summary>Сохраняет изменения автора после проверки формы.</summary>
        /// <param name="id">Идентификатор автора из маршрута.</param>
        /// <param name="form">Новые данные автора.</param>
        /// <returns>Переход к списку, форма с ошибками или ответ 404.</returns>
        [HttpPost]
        public IActionResult Edit([FromRoute] long id, AuthorFormViewModel form)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            if (!ModelState.IsValid || form.Name == null)
            {
                return View("Form", form);
            }

            if (!_authors.Update(id, form.Name, form.Description))
            {
                return NotFound();
            }

            TempData["Message"] = "Изменения сохранены.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Запрашивает подтверждение удаления.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <returns>Страница подтверждения или ответ 404.</returns>
        [HttpGet]
        public IActionResult Delete([FromRoute] long id)
        {
            Author? author = _authors.Find(id);
            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        /// <summary>Удаляет автора после подтверждения, если он не связан с альбомами.</summary>
        /// <param name="id">Идентификатор автора из маршрута.</param>
        /// <returns>Переход к списку, сообщение о связанных альбомах или ответ 404.</returns>
        [HttpPost]
        [ActionName(nameof(Delete))]
        public IActionResult DeleteConfirmed([FromRoute] long id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            if (_authors.Delete(id))
            {
                TempData["Message"] = "Автор удалён.";
                return RedirectToAction(nameof(Index));
            }

            Author? author = _authors.Find(id);
            if (author == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("", "У автора есть альбомы. Сначала назначьте им другого автора или удалите эти альбомы.");
            return View("Delete", author);
        }
    }
}
