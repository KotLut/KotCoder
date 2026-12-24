namespace KotCoder.Models
{
    /// <summary>Представляет альбом с данными его автора.</summary>
    public sealed class Album
    {
        private readonly long _id;
        private readonly long _authorId;
        private readonly string _authorName;
        private readonly string _title;
        private readonly string? _description;
        private readonly DateTimeOffset _createdAt;

        /// <summary>Создаёт объект по результату запроса альбомов и авторов.</summary>
        /// <param name="id">Идентификатор альбома.</param>
        /// <param name="authorId">Идентификатор автора.</param>
        /// <param name="authorName">Имя автора из таблицы Authors.</param>
        /// <param name="title">Название альбома.</param>
        /// <param name="description">Описание альбома.</param>
        /// <param name="createdAt">Дата и время создания.</param>
        /// <param name="pictureCount">Количество рисунков в альбоме.</param>
        /// <param name="cover">Первый рисунок в порядке просмотра или null.</param>
        public Album(long id,
            long authorId,
            string authorName,
            string title,
            string? description,
            DateTimeOffset createdAt,
            long pictureCount,
            Picture? cover)
        {
            _id = id;
            _authorId = authorId;
            _authorName = authorName;
            _title = title;
            _description = description;
            _createdAt = createdAt;
            PictureCount = pictureCount;
            Cover = cover;
        }

        /// <summary>Количество рисунков в альбоме.</summary>
        public long PictureCount { get; }

        /// <summary>Рисунок на обложке. У пустого альбома обложка не задана.</summary>
        public Picture? Cover { get; }

        /// <summary>Идентификатор альбома.</summary>
        public long Id
        {
            get { return _id; }
        }

        /// <summary>Идентификатор автора.</summary>
        public long AuthorId
        {
            get { return _authorId; }
        }

        /// <summary>Имя автора из таблицы Authors.</summary>
        public string AuthorName
        {
            get { return _authorName; }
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

        /// <summary>Дата и время создания.</summary>
        public DateTimeOffset CreatedAt
        {
            get { return _createdAt; }
        }
    }
}
