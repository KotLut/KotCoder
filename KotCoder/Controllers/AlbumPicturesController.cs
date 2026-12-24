using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.Sqlite;

namespace KotCoder.Controllers
{
    /// <summary>Управляет рисунками внутри одного альбома.</summary>
    [Route("Albums/{id:long:min(1)}/Pictures")]
    [AutoValidateAntiforgeryToken]
    public class AlbumPicturesController : Controller
    {
        private readonly ILogger<AlbumPicturesController> _logger;
        private readonly AlbumRepository _albums;
        private readonly PictureRepository _pictures;
        private readonly AlbumPictureRepository _links;

        /// <summary>Подключает данные альбома и библиотеки.</summary>
        /// <param name="albums">Альбомы.</param>
        /// <param name="pictures">Рисунки.</param>
        /// <param name="links">Связи альбомов с рисунками.</param>
        /// <param name="logger">Журнал ошибок сохранения.</param>
        public AlbumPicturesController(AlbumRepository albums, PictureRepository pictures,
            AlbumPictureRepository links, ILogger<AlbumPicturesController> logger)
        {
            _albums = albums;
            _pictures = pictures;
            _links = links;
            _logger = logger;
        }

        /// <summary>Показывает состав альбома.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <returns>Страница альбома или ответ 404.</returns>
        [HttpGet]
        public IActionResult Index([FromRoute] long id)
        {
            return ShowAlbum(id, "Index");
        }

        /// <summary>Открывает анимированный просмотр в порядке позиций альбома.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <returns>Страница просмотра или ответ 404.</returns>
        [HttpGet("Play")]
        public IActionResult Play([FromRoute] long id)
        {
            return ShowAlbum(id, "Play");
        }

        /// <summary>Получает альбом и его рисунки для выбранного представления.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="viewName">Имя представления состава или просмотра.</param>
        /// <returns>Представление с рисунками или ответ 404.</returns>
        private IActionResult ShowAlbum(long id, string viewName)
        {
            Album? album = _albums.Find(id);
            if (album == null)
            {
                return NotFound();
            }

            return View(viewName, new AlbumContentsViewModel(album, _links.GetItems(id)));
        }

        /// <summary>Предлагает выбрать рисунок или изменить его размещение.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="pictureId">Ключ связи при изменении.</param>
        /// <returns>Форма или ответ 404.</returns>
        [HttpGet("Add", Name = "AddPicture")]
        [HttpGet("{pictureId:long:min(1)}/Edit", Name = "EditPlacement")]
        public IActionResult Form([FromRoute] long id, [FromRoute] long? pictureId)
        {
            return ShowForm(id, pictureId, null);
        }

        /// <summary>Проверяет данные и записывает связь.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка при изменении.</param>
        /// <param name="form">Поля формы.</param>
        /// <returns>Форма с ошибками или переход к альбому.</returns>
        [HttpPost("Add")]
        [HttpPost("{pictureId:long:min(1)}/Edit")]
        public IActionResult Form([FromRoute] long id, [FromRoute] long? pictureId, AlbumPictureFormViewModel form)
        {
            if (form.PictureId == null || form.PictureId <= 0 || (pictureId.HasValue && pictureId != form.PictureId))
            {
                ModelState.Remove(nameof(form.PictureId));
                ModelState.AddModelError(nameof(form.PictureId), "Выберите доступный рисунок.");
            }

            if (form.Position == null || form.Position <= 0)
            {
                ModelState.Remove(nameof(form.Position));
                ModelState.AddModelError(nameof(form.Position), "Введите целое число от единицы.");
            }

            if (!ModelState.IsValid || !form.PictureId.HasValue || !form.Position.HasValue)
            {
                return ShowForm(id, pictureId, form);
            }

            bool saved = false;
            try
            {
                saved = _links.Save(id, form.PictureId.Value, form.Caption, form.Position.Value, pictureId.HasValue);
            }
            catch (SqliteException exception)
            {
                _logger.LogError(exception, "Ошибка записи состава альбома {AlbumId}", id);
                ModelState.AddModelError("", "Не удалось сохранить изменения. Проверьте данные и повторите попытку.");
                return ShowForm(id, pictureId, form);
            }

            if (!saved)
            {
                ModelState.AddModelError("", "Проверьте позицию и выбор рисунка. Каждый рисунок можно добавить только один раз.");
                return ShowForm(id, pictureId, form);
            }

            TempData["Message"] = pictureId.HasValue ? "Изменения сохранены." : "Рисунок добавлен в альбом.";
            return RedirectToAction(nameof(Index), new { id });
        }

        /// <summary>Готовит список доступных рисунков и границы позиции.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка при изменении.</param>
        /// <param name="submitted">Данные после ошибки или null при открытии.</param>
        /// <returns>Заполненная форма или ответ 404.</returns>
        private IActionResult ShowForm(long id, long? pictureId, AlbumPictureFormViewModel? submitted)
        {
            Album? album = _albums.Find(id);
            if (album == null)
            {
                return NotFound();
            }

            List<AlbumPicture> items = _links.GetItems(id);
            AlbumPictureFormViewModel form = submitted ?? new AlbumPictureFormViewModel();
            form.AlbumTitle = album.Title;
            if (pictureId.HasValue)
            {
                AlbumPicture? item = items.Find(entry => entry.Picture.Id == pictureId.Value);
                if (item == null)
                {
                    return NotFound();
                }

                form.Maximum = items.Count;
                form.PictureId = item.Picture.Id;
                form.Choices.Add(new SelectListItem(item.Picture.Title, item.Picture.Id.ToString()));
                if (submitted == null)
                {
                    form.Caption = item.Caption;
                    form.Position = item.Position;
                }
            }
            else
            {
                HashSet<long> used = items.Select(entry => entry.Picture.Id).ToHashSet();
                form.Choices = _pictures.GetAll()
                    .Where(picture => !used.Contains(picture.Id))
                    .Select(picture => new SelectListItem($"{picture.Title} (#{picture.Id})", picture.Id.ToString()))
                    .ToList();
                form.Maximum = items.Count + 1;
                if (submitted == null)
                {
                    form.Position = form.Maximum;
                }
            }

            return View("Form", form);
        }

        /// <summary>Запрашивает подтверждение удаления связи.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка.</param>
        /// <returns>Подтверждение или ответ 404.</returns>
        [HttpGet("{pictureId:long:min(1)}/Remove")]
        public IActionResult Remove([FromRoute] long id, [FromRoute] long pictureId)
        {
            AlbumPicture? item = _links.GetItems(id).Find(entry => entry.Picture.Id == pictureId);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        /// <summary>Убирает рисунок только из текущего альбома.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка.</param>
        /// <returns>Переход к альбому или ответ 404.</returns>
        [HttpPost("{pictureId:long:min(1)}/Remove")]
        [ActionName(nameof(Remove))]
        public IActionResult RemoveConfirmed([FromRoute] long id, [FromRoute] long pictureId)
        {
            try
            {
                if (!_links.Remove(id, pictureId))
                {
                    return NotFound();
                }
            }
            catch (SqliteException exception)
            {
                _logger.LogError(exception, "Ошибка удаления связи из альбома {AlbumId}", id);
                ModelState.AddModelError("", "Не удалось убрать рисунок. Повторите попытку.");
                return Remove(id, pictureId);
            }

            TempData["Message"] = "Рисунок убран из альбома. Оригинал остался в библиотеке.";
            return RedirectToAction(nameof(Index), new { id });
        }
    }
}
