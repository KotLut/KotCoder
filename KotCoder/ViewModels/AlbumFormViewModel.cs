using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KotCoder.ViewModels
{
    /// <summary>Содержит поля формы альбома и доступных авторов.</summary>
    public sealed class AlbumFormViewModel
    {
        private string? _title;
        private string? _description;
        private long? _authorId;
        private List<SelectListItem> _authors = new List<SelectListItem>();

        /// <summary>Название без пробелов по краям.</summary>
        [Display(Name = "Название")]
        [Required(ErrorMessage = "Введите название альбома.")]
        [StringLength(150, ErrorMessage = "Введите не более 150 символов.")]
        [RegularExpression(@"[^\x00\r\n]+", ErrorMessage = "Введите название в одну строку без нулевых символов.")]
        public string? Title
        {
            get { return _title; }
            set { _title = value?.Trim(); }
        }

        /// <summary>Идентификатор выбранного автора.</summary>
        [Display(Name = "Автор")]
        [Required(ErrorMessage = "Выберите автора.")]
        public long? AuthorId
        {
            get { return _authorId; }
            set { _authorId = value; }
        }

        /// <summary>Необязательное описание альбома.</summary>
        [Display(Name = "Описание")]
        [StringLength(2000, ErrorMessage = "Введите не более 2000 символов.")]
        [RegularExpression(@"[^\x00]*", ErrorMessage = "Удалите нулевые символы из описания.")]
        public string? Description
        {
            get { return _description; }
            set { _description = value?.Trim(); }
        }

        /// <summary>Варианты для списка авторов, полученные на сервере.</summary>
        [BindNever]
        public List<SelectListItem> Authors
        {
            get { return _authors; }
            set { _authors = value; }
        }
    }
}
