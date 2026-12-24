using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KotCoder.ViewModels
{
    /// <summary>Поля размещения рисунка в альбоме.</summary>
    public sealed class AlbumPictureFormViewModel
    {
        private long? _pictureId;
        private int? _position;
        private string? _caption;
        private List<SelectListItem> _choices = new List<SelectListItem>();
        private int _maximum;
        private string _albumTitle = "";

        /// <summary>Выбранный рисунок.</summary>
        [Display(Name = "Рисунок")]
        [Required(ErrorMessage = "Выберите рисунок.")]
        public long? PictureId
        {
            get { return _pictureId; }
            set { _pictureId = value; }
        }

        /// <summary>Порядковый номер.</summary>
        [Display(Name = "Позиция")]
        [Required(ErrorMessage = "Укажите позицию.")]
        public int? Position
        {
            get { return _position; }
            set { _position = value; }
        }

        /// <summary>Подпись в альбоме.</summary>
        [Display(Name = "Подпись")]
        [StringLength(500, ErrorMessage = "Максимум 500 символов.")]
        [RegularExpression(@"[^\x00]*", ErrorMessage = "Удалите нулевые символы.")]
        public string? Caption
        {
            get { return _caption; }
            set { _caption = value; }
        }

        /// <summary>Доступные рисунки.</summary>
        [BindNever]
        public List<SelectListItem> Choices
        {
            get { return _choices; }
            set { _choices = value; }
        }

        /// <summary>Последняя доступная позиция.</summary>
        [BindNever]
        public int Maximum
        {
            get { return _maximum; }
            set { _maximum = value; }
        }

        /// <summary>Название альбома.</summary>
        [BindNever]
        public string AlbumTitle
        {
            get { return _albumTitle; }
            set { _albumTitle = value; }
        }
    }
}
