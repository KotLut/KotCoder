using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KotCoder.Controllers
{
    /// <summary>Управляет альбомами и их связью с авторами.</summary>
    [AutoValidateAntiforgeryToken]
    public class AlbumsController : Controller
    {
        private readonly AlbumRepository _albums;
        private readonly AuthorRepository _authors;

        /// <summary>Подключает хранилища альбомов и авторов.</summary>
        /// <param name="albums">Репозиторий альбомов.</param>
        /// <param name="authors">Репозиторий авторов.</param>
        public AlbumsController(AlbumRepository albums, AuthorRepository authors)
        {
            _albums = albums;
            _authors = authors;
        }

        /// <summary>Открывает список альбомов.</summary>
        /// <returns>Альбомы с данными авторов.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View(_albums.GetAll());
        }

        /// <summary>Открывает пустую форму альбома.</summary>
        /// <param name="authorId">Автор, со страницы которого открыта форма.</param>
        /// <returns>Форма с доступными авторами.</returns>
        [HttpGet]
        public IActionResult Create([FromQuery] long? authorId)
        {
            return ShowForm(new AlbumFormViewModel { AuthorId = authorId });
        }

        /// <summary>Добавляет альбом выбранному автору.</summary>
        /// <param name="form">Данные нового альбома.</param>
        /// <returns>Форма с ошибками или переход к списку.</returns>
        [HttpPost]
        public IActionResult Create(AlbumFormViewModel form)
        {
            return Save(form, null);
        }

        /// <summary>Заполняет форму текущими данными альбома.</summary>
        /// <param name="id">Идентификатор альбома.</param>
        /// <returns>Форма редактирования или ответ 404.</returns>
        [HttpGet]
        public IActionResult Edit([FromRoute] long id)
        {
            Album? album = _albums.Find(id);
            if (album == null)
            {
                return NotFound();
            }

            AlbumFormViewModel form = new AlbumFormViewModel();
            form.Title = album.Title;
            form.AuthorId = album.AuthorId;
            form.Description = album.Description;
            return ShowForm(form);
        }

        /// <summary>Изменяет альбом и его автора.</summary>
        /// <param name="id">Ключ альбома из маршрута.</param>
        /// <param name="form">Новые данные альбома.</param>
        /// <returns>Переход к списку, форма с ошибками или ответ 404.</returns>
        [HttpPost]
        public IActionResult Edit([FromRoute] long id, AlbumFormViewModel form)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            return Save(form, id);
        }

        /// <summary>Проверяет поля и сохраняет альбом при наличии автора.</summary>
        /// <param name="form">Значения полей формы.</param>
        /// <param name="id">Ключ изменяемого альбома или null при добавлении.</param>
        /// <returns>Список после сохранения, форма с ошибками или ответ 404.</returns>
        private IActionResult Save(AlbumFormViewModel form, long? id)
        {
            if (form.AuthorId == null || form.AuthorId <= 0)
            {
                ModelState.Remove(nameof(form.AuthorId));
                ModelState.AddModelError(nameof(form.AuthorId), "Выберите автора из списка.");
            }

            if (!ModelState.IsValid || form.Title == null || form.AuthorId == null)
            {
                return ShowForm(form);
            }

            bool saved = id.HasValue
                ? _albums.Update(id.Value, form.AuthorId.Value, form.Title, form.Description)
                : _albums.Create(form.AuthorId.Value, form.Title, form.Description);

            if (!saved)
            {
                if (id.HasValue && _albums.Find(id.Value) == null)
                {
                    return NotFound();
                }

                ModelState.AddModelError(nameof(form.AuthorId), "Автор не найден. Выберите другого автора.");
                return ShowForm(form);
            }

            TempData["Message"] = id.HasValue ? "Изменения сохранены." : "Альбом создан.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Загружает список авторов перед каждым показом формы.</summary>
        /// <param name="form">Введённые данные альбома.</param>
        /// <returns>Форма с отсортированным списком авторов.</returns>
        private IActionResult ShowForm(AlbumFormViewModel form)
        {
            form.Authors = _authors.GetAll()
                .OrderBy(author => author.Name, StringComparer.CurrentCultureIgnoreCase)
                .Select(author => new SelectListItem($"{author.Name} (#{author.Id})", author.Id.ToString()))
                .ToList();
            return View("Form", form);
        }

        /// <summary>Запрашивает подтверждение удаления альбома.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <returns>Страница подтверждения или ответ 404.</returns>
        [HttpGet]
        public IActionResult Delete([FromRoute] long id)
        {
            Album? album = _albums.Find(id);
            if (album == null)
            {
                return NotFound();
            }

            return View(album);
        }

        /// <summary>Удаляет подтверждённый альбом.</summary>
        /// <param name="id">Ключ альбома из маршрута.</param>
        /// <returns>Переход к списку или ответ 404.</returns>
        [HttpPost]
        [ActionName(nameof(Delete))]
        public IActionResult DeleteConfirmed([FromRoute] long id)
        {
            if (id <= 0 || !_albums.Delete(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Альбом удалён.";
            return RedirectToAction(nameof(Index));
        }
    }
}
