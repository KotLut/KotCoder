namespace KotCoder.Models
{
    /// <summary>Рисунок в конкретном альбоме.</summary>
    public sealed class AlbumPicture
    {
        private readonly long _albumId;
        private readonly Picture _picture;
        private readonly string? _caption;
        private readonly int _position;

        /// <summary>Инициализирует объект AlbumPicture.</summary>
        /// <param name="albumId">Ключ альбома.</param>
        /// <param name="picture">Рисунок из библиотеки.</param>
        /// <param name="caption">Подпись в этом альбоме.</param>
        /// <param name="position">Порядковый номер от единицы.</param>
        public AlbumPicture(long albumId,
            Picture picture,
            string? caption,
            int position)
        {
            _albumId = albumId;
            _picture = picture;
            _caption = caption;
            _position = position;
        }

        /// <summary>Ключ альбома.</summary>
        public long AlbumId
        {
            get { return _albumId; }
        }

        /// <summary>Рисунок из библиотеки.</summary>
        public Picture Picture
        {
            get { return _picture; }
        }

        /// <summary>Подпись в этом альбоме.</summary>
        public string? Caption
        {
            get { return _caption; }
        }

        /// <summary>Порядковый номер от единицы.</summary>
        public int Position
        {
            get { return _position; }
        }
    }
}
