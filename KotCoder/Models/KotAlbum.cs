namespace KotCoder.Models
{
    /// <summary>Переносимая копия альбома без ключей локальной базы.</summary>
    public sealed class KotAlbum
    {
        private readonly int _version;
        private readonly string _title;
        private readonly string? _description;
        private readonly string _author;
        private readonly string? _authorDescription;
        private readonly DateTimeOffset _createdAt;
        private readonly KotPicture[] _pictures;

        /// <summary>Инициализирует объект KotAlbum.</summary>
        /// <param name="version">Версия формата файла.</param>
        /// <param name="title">Название альбома.</param>
        /// <param name="description">Описание альбома.</param>
        /// <param name="author">Имя автора.</param>
        /// <param name="authorDescription">Описание автора.</param>
        /// <param name="createdAt">Дата создания исходного альбома.</param>
        /// <param name="pictures">Рисунки в порядке показа.</param>
        public KotAlbum(int version,
            string title,
            string? description,
            string author,
            string? authorDescription,
            DateTimeOffset createdAt,
            KotPicture[] pictures)
        {
            _version = version;
            _title = title;
            _description = description;
            _author = author;
            _authorDescription = authorDescription;
            _createdAt = createdAt;
            _pictures = pictures;
        }

        /// <summary>Версия формата файла.</summary>
        public int Version
        {
            get { return _version; }
        }

        /// <summary>Название альбома.</summary>
        public string Title
        {
            get { return _title; }
        }

        /// <summary>Описание альбома.</summary>
        public string? Description
        {
            get { return _description; }
        }

        /// <summary>Имя автора.</summary>
        public string Author
        {
            get { return _author; }
        }

        /// <summary>Описание автора.</summary>
        public string? AuthorDescription
        {
            get { return _authorDescription; }
        }

        /// <summary>Дата создания исходного альбома.</summary>
        public DateTimeOffset CreatedAt
        {
            get { return _createdAt; }
        }

        /// <summary>Рисунки в порядке показа.</summary>
        public KotPicture[] Pictures
        {
            get { return _pictures; }
        }
    }
}
