using KotCoder.Models;
using KotCoder.Services;

namespace KotCoder.ViewModels
{
    /// <summary>Подготавливает рисунок и подпись для воспроизведения в браузере.</summary>
    public sealed class PlaybackSlide
    {
        private readonly string _title;
        private readonly string _color;
        private readonly string? _caption;
        private readonly string[] _groups;

        /// <summary>Разбирает группы RLE. Повреждённый рисунок получает пустой список групп.</summary>
        /// <param name="item">Рисунок с подписью в текущем альбоме.</param>
        public PlaybackSlide(AlbumPicture item)
        {
            _title = item.Picture.Title;
            _color = item.Picture.Color;
            _caption = item.Caption;
            try
            {
                _groups = RleCodec.ReadGroups(item.Picture.EncodedData).ToArray();
            }
            catch (FormatException)
            {
                _groups = Array.Empty<string>();
            }
        }

        /// <summary>Название рисунка в библиотеке.</summary>
        public string Title
        {
            get { return _title; }
        }

        /// <summary>Цвет символов рисунка.</summary>
        public string Color
        {
            get { return _color; }
        }

        /// <summary>Подпись, выбранная для этого альбома.</summary>
        public string? Caption
        {
            get { return _caption; }
        }

        /// <summary>Последовательность готовых групп для отрисовки.</summary>
        public IReadOnlyList<string> Groups
        {
            get { return _groups; }
        }
    }
}
