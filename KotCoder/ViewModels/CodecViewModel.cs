using System.ComponentModel.DataAnnotations;
using KotCoder.Services;

namespace KotCoder.ViewModels
{
    /// <summary>Хранит оба поля страницы кодировщика без обрезки пробелов.</summary>
    public sealed class CodecViewModel
    {
        private string? _art;
        private string? _data;

        /// <summary>Исходный или восстановленный рисунок.</summary>
        [Display(Name = "Рисунок")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [StringLength(RleCodec.MaxLength, ErrorMessage = "Рисунок превышает лимит в 100 000 единиц UTF-16.")]
        public string? Art
        {
            get { return _art; }
            set { _art = value; }
        }

        /// <summary>Строка RLE с видимыми переносами строк.</summary>
        [Display(Name = "Код RLE")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [StringLength(RleDisplay.MaxLength, ErrorMessage = "Код превышает лимит в 400 000 единиц UTF-16.")]
        public string? Data
        {
            get { return _data; }
            set { _data = value; }
        }
    }
}
