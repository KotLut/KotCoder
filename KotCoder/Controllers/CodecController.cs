using KotCoder.Data.Repositories;
using KotCoder.Models;
using KotCoder.Services;
using KotCoder.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KotCoder.Controllers
{
    /// <summary>Показывает и преобразует рисунки без изменения библиотеки.</summary>
    [AutoValidateAntiforgeryToken]
    public class CodecController : Controller
    {
        private readonly PictureRepository _pictures;

        /// <summary>Подключает библиотеку для просмотра сохранённого кода.</summary>
        /// <param name="pictures">Репозиторий рисунков.</param>
        public CodecController(PictureRepository pictures)
        {
            _pictures = pictures;
        }

        /// <summary>Открывает пустую форму или загружает рисунок библиотеки.</summary>
        /// <param name="id">Необязательный ключ рисунка.</param>
        /// <returns>Кодировщик или ответ 404 для неизвестного рисунка.</returns>
        [HttpGet]
        public IActionResult Index([FromRoute] long? id)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }

            CodecViewModel form = new CodecViewModel();
            if (id.HasValue)
            {
                Picture? picture = _pictures.Find(id.Value);
                if (picture == null)
                {
                    return NotFound();
                }

                ViewData["PictureTitle"] = picture.Title;
                form.Data = RleDisplay.Format(picture.EncodedData);
                RestoreArt(form, picture.EncodedData);
            }

            return View(form);
        }

        /// <summary>Кодирует исходный рисунок с сохранением отступов.</summary>
        /// <param name="form">Рисунок из формы.</param>
        /// <returns>Страница с результатом или сообщением об ошибке.</returns>
        [HttpPost]
        public IActionResult Encode(CodecViewModel form)
        {
            // Поле результата заменяем только при успешном преобразовании.
            ModelState.Remove(nameof(form.Data));
            if (string.IsNullOrEmpty(form.Art) || form.Art.Contains('\0'))
            {
                ModelState.AddModelError(nameof(form.Art), "Введите рисунок без нулевых символов.");
            }
            else if (ModelState.IsValid)
            {
                form.Data = RleDisplay.Format(RleCodec.Encode(form.Art));
                ViewData["Result"] = nameof(form.Data);
            }

            return View("Index", form);
        }

        /// <summary>Проверяет ввод и декодирует строку из поля RLE.</summary>
        /// <param name="form">Отображаемый код.</param>
        /// <returns>Страница с рисунком или объяснением ошибки.</returns>
        [HttpPost]
        public IActionResult Decode(CodecViewModel form)
        {
            ModelState.Remove(nameof(form.Art));
            if (string.IsNullOrEmpty(form.Data) || form.Data.Contains('\0'))
            {
                ModelState.AddModelError(nameof(form.Data), "Введите код RLE без нулевых символов.");
            }
            else if (ModelState.IsValid)
            {
                string? data = RleDisplay.Parse(form.Data);
                if (data == null)
                {
                    ModelState.AddModelError(nameof(form.Data), "Проверьте обратные косые черты. Для одной черты введите две.");
                }
                else
                {
                    RestoreArt(form, data);
                    if (ModelState.IsValid)
                    {
                        ViewData["Result"] = nameof(form.Art);
                    }
                }
            }

            return View("Index", form);
        }

        /// <summary>Восстанавливает рисунок или сообщает о повреждённой группе.</summary>
        /// <param name="form">Поля кодировщика.</param>
        /// <param name="data">Строка RLE без экранного представления.</param>
        private void RestoreArt(CodecViewModel form, string data)
        {
            string? error = null;
            string? art = RleCodec.Decode(data, out error);
            if (error != null)
            {
                ModelState.AddModelError(nameof(form.Data), error);
                return;
            }

            form.Art = art;
        }
    }
}
