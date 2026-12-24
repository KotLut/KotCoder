using System.ComponentModel.DataAnnotations;

namespace KotCoder.ViewModels
{
    /// <summary>
    /// Содержит поля формы создания и редактирования автора.
    /// </summary>
    public sealed class AuthorFormViewModel
    {
        private string? _name;
        private string? _description;

        /// <summary>Имя или псевдоним без пробелов по краям.</summary>
        [Display(Name = "Имя или псевдоним")]
        [Required(ErrorMessage = "Введите имя или псевдоним.")]
        [StringLength(100, ErrorMessage = "Введите не более 100 символов.")]
        [RegularExpression(@"[^\x00\r\n]+", ErrorMessage = "Введите имя в одну строку без нулевых символов.")]
        public string? Name
        {
            get { return _name; }
            set { _name = value?.Trim(); }
        }

        /// <summary>Необязательное описание автора.</summary>
        [Display(Name = "Описание")]
        [StringLength(1000, ErrorMessage = "Введите не более 1000 символов.")]
        [RegularExpression(@"[^\x00]*", ErrorMessage = "Удалите нулевые символы из описания.")]
        public string? Description
        {
            get { return _description; }
            set { _description = value?.Trim(); }
        }
    }
}
