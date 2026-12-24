using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.Services;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>Управляет библиотекой рисунков.</summary>
    [AutoValidateAntiforgeryToken]
    public class PicturesController : Controller
    {
        private readonly PictureRepository _pictures;

        /// <summary>Подключает библиотеку.</summary>
        /// <param name="pictures">Репозиторий рисунков.</param>
        public PicturesController(PictureRepository pictures)
        {
            _pictures = pictures;
        }

        /// <summary>Показывает все рисунки.</summary>
        /// <returns>Страница библиотеки.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View(_pictures.GetAll());
        }

        /// <summary>Открывает форму нового рисунка.</summary>
        /// <returns>Пустая форма.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new PictureFormViewModel());
        }

        /// <summary>Добавляет рисунок.</summary>
        /// <param name="form">Данные рисунка.</param>
        /// <returns>Переход в библиотеку или ошибки проверки.</returns>
        [HttpPost]
        public IActionResult Create(PictureFormViewModel form)
        {
            return Save(null, form);
        }

        /// <summary>Декодирует рисунок для редактирования.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <returns>Заполненная форма или ответ 404.</returns>
        [HttpGet]
        public IActionResult Edit([FromRoute] long id)
        {
            Picture? picture = _pictures.Find(id);
            if (picture == null)
            {
                return NotFound();
            }

            PictureFormViewModel form = new PictureFormViewModel();
            form.Title = picture.Title;
            form.Color = picture.Color;
            form.Art = RleCodec.Decode(picture.EncodedData);
            if (form.Art == null)
            {
                ModelState.AddModelError(nameof(form.Art), "Данные повреждены. Введите рисунок заново или отмените изменение.");
            }

            return View("Form", form);
        }

        /// <summary>Обновляет оригинал рисунка.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <param name="form">Данные формы.</param>
        /// <returns>Результат сохранения.</returns>
        [HttpPost]
        public IActionResult Edit([FromRoute] long id, PictureFormViewModel form)
        {
            return Save(id, form);
        }

        /// <summary>Проверяет и кодирует текст перед записью.</summary>
        /// <param name="id">Ключ рисунка или null для добавления.</param>
        /// <param name="form">Введённые данные.</param>
        /// <returns>Форма, ответ 404 или переход в библиотеку.</returns>
        private IActionResult Save(long? id, PictureFormViewModel form)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            if (!ModelState.IsValid || form.Art == null || form.Title == null || form.Color == null)
            {
                return View("Form", form);
            }

            if (!_pictures.Save(id, form.Title, RleCodec.Encode(form.Art), form.Color))
            {
                return NotFound();
            }

            TempData["Message"] = id.HasValue ? "Рисунок обновлён." : "Рисунок добавлен.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Запрашивает подтверждение удаления.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <returns>Страница подтверждения или ответ 404.</returns>
        [HttpGet]
        public IActionResult Delete([FromRoute] long id)
        {
            Picture? picture = _pictures.Find(id);
            if (picture == null)
            {
                return NotFound();
            }

            return View(picture);
        }

        /// <summary>Удаляет оригинал после проверки связей.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <returns>Переход в библиотеку, сообщение о связях или ответ 404.</returns>
        [HttpPost]
        [ActionName(nameof(Delete))]
        public IActionResult DeleteConfirmed([FromRoute] long id)
        {
            if (_pictures.Delete(id))
            {
                TempData["Message"] = "Рисунок удалён.";
                return RedirectToAction(nameof(Index));
            }

            Picture? picture = _pictures.Find(id);
            if (picture == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("", "Рисунок используется. Сначала уберите его из всех альбомов.");
            return View("Delete", picture);
        }
    }
}
