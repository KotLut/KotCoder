using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace KotCoder.Controllers
{
    /// <summary>Отвечает за передачу альбомов через файлы .kot.</summary>
    [AutoValidateAntiforgeryToken]
    public sealed class GiftsController : Controller
    {
        private readonly GiftRepository _gifts;
        private readonly ILogger<GiftsController> _logger;

        /// <summary>Подключает хранилище и журнал ошибок.</summary>
        /// <param name="gifts">Хранилище альбомов.</param>
        /// <param name="logger">Журнал приложения.</param>
        public GiftsController(GiftRepository gifts, ILogger<GiftsController> logger)
        {
            _gifts = gifts;
            _logger = logger;
        }

        /// <summary>Скачивает выбранный альбом без локальных идентификаторов.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <returns>Файл, сообщение об ошибке или ответ 404.</returns>
        [HttpGet]
        public IActionResult Export([FromRoute] long id)
        {
            try
            {
                KotAlbum? album = _gifts.Read(id);
                if (album == null)
                {
                    return NotFound();
                }

                string filename = string.Join("_", album.Title.Split(Path.GetInvalidFileNameChars()));
                return File(KotFileService.Export(album), "application/octet-stream", $"KotCoder-{filename}.kot");
            }
            catch (InvalidDataException exception)
            {
                TempData["ExportError"] = exception.Message;
            }
            catch (SqliteException exception)
            {
                _logger.LogError(exception, "Ошибка чтения альбома {AlbumId}", id);
                TempData["ExportError"] = "Не удалось прочитать альбом. Повторите попытку.";
            }

            return RedirectToAction("Index", "Albums");
        }

        /// <summary>Открывает форму выбора файла.</summary>
        /// <returns>Страница импорта.</returns>
        [HttpGet]
        public IActionResult Import()
        {
            return View();
        }

        /// <summary>Проверяет файл и открывает просмотр после успешной записи.</summary>
        /// <param name="file">Загруженный файл .kot.</param>
        /// <returns>Форма с ошибкой или переход к новой копии.</returns>
        [HttpPost]
        public IActionResult Import(IFormFile? file)
        {
            KotAlbum? album = ReadFile(file);
            if (album == null)
            {
                return View();
            }

            try
            {
                long id = _gifts.Insert(album);
                return RedirectToAction("Play", "AlbumPictures", new { id });
            }
            catch (SqliteException exception)
            {
                _logger.LogError(exception, "Ошибка записи подарочного альбома");
                ModelState.AddModelError("", "Не удалось сохранить альбом. Импорт отменён. Повторите попытку.");
            }

            return View();
        }

        /// <summary>Проверяет подарок и показывает обложку без записи в базу.</summary>
        /// <param name="file">Выбранный файл .kot.</param>
        /// <returns>Данные альбома или сообщение об ошибке.</returns>
        [HttpPost]
        public IActionResult Preview(IFormFile? file)
        {
            KotAlbum? album = ReadFile(file);
            if (album == null)
            {
                string? error = ModelState.Values.SelectMany(value => value.Errors)
                    .FirstOrDefault()?.ErrorMessage;
                return BadRequest(new { error = error ?? "Проверьте файл." });
            }

            KotPicture? cover = album.Pictures.FirstOrDefault();
            return Json(new
            {
                album.Title,
                album.Author,
                count = album.Pictures.Length,
                art = cover == null ? null : RleCodec.Decode(cover.EncodedData),
                color = cover?.Color
            });
        }

        /// <summary>Проверяет размер, расширение и содержимое подарка.</summary>
        /// <param name="file">Загруженный файл.</param>
        /// <returns>Проверенный альбом или null при ошибке.</returns>
        private KotAlbum? ReadFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Выберите непустой файл .kot.");
            }
            else if (!string.Equals(Path.GetExtension(file.FileName), ".kot", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "Выберите файл с расширением .kot.");
            }
            else if (file.Length > KotFileService.MaxBytes)
            {
                ModelState.AddModelError("", "Файл больше 5 МиБ.");
            }

            if (!ModelState.IsValid || file == null)
            {
                return null;
            }

            try
            {
                using Stream stream = file.OpenReadStream();
                return KotFileService.Import(stream);
            }
            catch (InvalidDataException exception)
            {
                ModelState.AddModelError("", exception.Message);
            }
            catch (IOException exception)
            {
                _logger.LogError(exception, "Не удалось прочитать файл альбома");
                ModelState.AddModelError("", "Не удалось прочитать файл. Выберите его заново.");
            }

            return null;
        }
    }
}
