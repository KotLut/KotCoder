using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.Services;
using Microsoft.Data.Sqlite;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>Обрабатывает запросы раздела «Авторы».</summary>
    [AutoValidateAntiforgeryToken]
    public class AuthorsController : Controller
    {
        private readonly AuthorRepository _authors;
        private readonly PictureRepository _pictures;
        private readonly AlbumRepository _albums;

        /// <summary>Подключает хранилище авторов.</summary>
        /// <param name="authors">Репозиторий авторов.</param>
        /// <param name="pictures">Библиотека рисунков.</param>
        /// <param name="albums">Хранилище альбомов.</param>
        public AuthorsController(AuthorRepository authors, PictureRepository pictures, AlbumRepository albums)
        {
            _authors = authors;
            _pictures = pictures;
            _albums = albums;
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

        /// <summary>Показывает профиль автора, альбомы и рисунки без повторов.</summary>
        /// <param name="id">Ключ автора.</param>
        /// <returns>Профиль или ответ 404.</returns>
        [HttpGet]
        public IActionResult Profile([FromRoute] long id)
        {
            Author? author = _authors.Find(id);
            if (author == null)
            {
                return NotFound();
            }

            return View(new AuthorProfileViewModel(author, _albums.GetAll(id), _pictures.GetAll(id)));
        }

        /// <summary>Открывает пустую форму автора.</summary>
        /// <returns>Форма добавления.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return ShowForm(new AuthorFormViewModel());
        }

        /// <summary>Проверяет данные и добавляет автора.</summary>
        /// <param name="form">Поля формы.</param>
        /// <returns>Форма с ошибками или переход к списку.</returns>
        [HttpPost]
        public IActionResult Create(AuthorFormViewModel form)
        {
            return Save(null, form);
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
            form.AvatarPictureId = author.Avatar?.Id;
            return ShowForm(form);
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

            return Save(id, form);
        }

        /// <summary>Загружает библиотеку для выбора аватара.</summary>
        /// <param name="form">Данные формы.</param>
        /// <returns>Заполненная форма.</returns>
        private IActionResult ShowForm(AuthorFormViewModel form)
        {
            form.Pictures = _pictures.GetAll();
            return View("Form", form);
        }

        /// <summary>Проверяет выбранный рисунок и сохраняет автора.</summary>
        /// <param name="id">Ключ автора или null для новой записи.</param>
        /// <param name="form">Данные формы.</param>
        /// <returns>Переход после сохранения, форма с ошибками или ответ 404.</returns>
        private IActionResult Save(long? id, AuthorFormViewModel form)
        {
            if (form.AvatarPictureId is long pictureId)
            {
                Picture? picture = _pictures.Find(pictureId);
                if (picture == null || RleCodec.Decode(picture.EncodedData) == null)
                {
                    ModelState.AddModelError(nameof(form.AvatarPictureId), "Выберите доступный рисунок.");
                }
            }

            if (!ModelState.IsValid || form.Name == null)
            {
                return ShowForm(form);
            }

            try
            {
                if (id == null)
                {
                    _authors.Create(form.Name, form.Description, form.AvatarPictureId);
                    TempData["Message"] = "Автор добавлен.";
                    return RedirectToAction(nameof(Index));
                }

                if (!_authors.Update(id.Value, form.Name, form.Description, form.AvatarPictureId))
                {
                    return NotFound();
                }

                TempData["Message"] = "Изменения сохранены.";
                return RedirectToAction(nameof(Profile), new { id });
            }
            catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == 787)
            {
                ModelState.AddModelError(nameof(form.AvatarPictureId), "Рисунок удалён. Выберите другой.");
                return ShowForm(form);
            }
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
