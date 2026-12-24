namespace KotCoder.Models
{
    /// <summary>Рисунок и его подпись в подарочном альбоме.</summary>
    public sealed class KotPicture
    {
        private readonly string _title;
        private readonly string _encodedData;
        private readonly string _color;
        private readonly string? _caption;

        /// <summary>Инициализирует объект KotPicture.</summary>
        /// <param name="title">Название рисунка.</param>
        /// <param name="encodedData">Исходная строка RLE.</param>
        /// <param name="color">Цвет рисунка.</param>
        /// <param name="caption">Подпись в альбоме.</param>
        public KotPicture(string title,
            string encodedData,
            string color,
            string? caption)
        {
            _title = title;
            _encodedData = encodedData;
            _color = color;
            _caption = caption;
        }

        /// <summary>Название рисунка.</summary>
        public string Title
        {
            get { return _title; }
        }

        /// <summary>Исходная строка RLE.</summary>
        public string EncodedData
        {
            get { return _encodedData; }
        }

        /// <summary>Цвет рисунка.</summary>
        public string Color
        {
            get { return _color; }
        }

        /// <summary>Подпись в альбоме.</summary>
        public string? Caption
        {
            get { return _caption; }
        }
    }
}
