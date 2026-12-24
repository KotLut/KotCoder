namespace KotCoder.Models
{
    /// <summary>
    /// Представляет автора из библиотеки альбомов.
    /// </summary>
    public sealed class Author
    {
        private readonly long _id;
        private readonly string _name;
        private readonly string? _description;

        /// <summary>
        /// Создаёт автора по данным из таблицы Authors.
        /// </summary>
        /// <param name="id">Идентификатор записи.</param>
        /// <param name="name">Имя или псевдоним.</param>
        /// <param name="description">Описание автора, если оно задано.</param>
        /// <param name="avatar">Выбранный рисунок или null.</param>
        public Author(long id, string name, string? description, Picture? avatar = null)
        {
            _id = id;
            _name = name;
            _description = description;
            Avatar = avatar;
        }

        /// <summary>Рисунок профиля из общей библиотеки.</summary>
        public Picture? Avatar { get; }

        /// <summary>Идентификатор автора.</summary>
        public long Id
        {
            get { return _id; }
        }

        /// <summary>Имя или псевдоним автора.</summary>
        public string Name
        {
            get { return _name; }
        }

        /// <summary>Дополнительная информация об авторе.</summary>
        public string? Description
        {
            get { return _description; }
        }
    }
}
