namespace KotCoder.Models
{
    /// <summary>Рисунок общей библиотеки.</summary>
    public sealed class Picture
    {
        private readonly long _id;
        private readonly string _title;
        private readonly string _encodedData;
        private readonly string _color;

        /// <summary>Инициализирует объект Picture.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <param name="title">Название рисунка.</param>
        /// <param name="encodedData">Данные RLE.</param>
        /// <param name="color">Цвет в формате #RRGGBB.</param>
        public Picture(long id,
            string title,
            string encodedData,
            string color)
        {
            _id = id;
            _title = title;
            _encodedData = encodedData;
            _color = color;
        }

        /// <summary>Ключ рисунка.</summary>
        public long Id
        {
            get { return _id; }
        }

        /// <summary>Название рисунка.</summary>
        public string Title
        {
            get { return _title; }
        }

        /// <summary>Данные RLE.</summary>
        public string EncodedData
        {
            get { return _encodedData; }
        }

        /// <summary>Цвет в формате #RRGGBB.</summary>
        public string Color
        {
            get { return _color; }
        }
    }
}
