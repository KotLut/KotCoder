using System.ComponentModel.DataAnnotations;
using KotCoder.Services;

namespace KotCoder.ViewModels
{
    /// <summary>Поля редактирования рисунка.</summary>
    public sealed class PictureFormViewModel
    {
        private string? _title;
        private string? _art;
        private string? _color = "#60e7cf";

        /// <summary>Название рисунка.</summary>
        [Display(Name = "Название")]
        [Required(ErrorMessage = "Введите название рисунка.")]
        [StringLength(150, ErrorMessage = "Максимум 150 символов.")]
        [RegularExpression(@"[^\x00\r\n]+", ErrorMessage = "Введите название в одну строку без нулевых символов.")]
        public string? Title
        {
            get { return _title; }
            set { _title = value?.Trim(); }
        }

        /// <summary>Исходный текст с сохранением отступов.</summary>
        [Display(Name = "Рисунок")]
        [Required(ErrorMessage = "Введите рисунок.")]
        [StringLength(RleCodec.MaxLength, ErrorMessage = "Рисунок превышает 100 000 символов.")]
        [RegularExpression(@"[^\x00]+", ErrorMessage = "Удалите нулевые символы.")]
        public string? Art
        {
            get { return _art; }
            set { _art = value; }
        }

        /// <summary>Цвет текста.</summary>
        [Display(Name = "Цвет")]
        [Required(ErrorMessage = "Укажите цвет.")]
        [RegularExpression("#[a-fA-F0-9]{6}", ErrorMessage = "Введите цвет в формате #RRGGBB.")]
        public string? Color
        {
            get { return _color; }
            set { _color = value; }
        }
    }
}
