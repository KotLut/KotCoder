using KotCoder.Models;

namespace KotCoder.ViewModels
{
    /// <summary>Сводка и миниатюры главной страницы.</summary>
    public sealed class HomeViewModel
    {
        private readonly long _authorCount;
        private readonly long _albumCount;
        private readonly long _pictureCount;
        private readonly IReadOnlyList<Author> _authors;
        private readonly IReadOnlyList<Picture?> _covers;
        private readonly IReadOnlyList<Picture> _pictures;

        /// <summary>Инициализирует объект HomeViewModel.</summary>
        /// <param name="authorCount">Количество авторов.</param>
        /// <param name="albumCount">Количество альбомов.</param>
        /// <param name="pictureCount">Количество рисунков.</param>
        /// <param name="authors">Последние авторы.</param>
        /// <param name="covers">Первые рисунки альбомов или null для пустых альбомов.</param>
        /// <param name="pictures">Новые рисунки для колоды.</param>
        public HomeViewModel(long authorCount,
            long albumCount,
            long pictureCount,
            IReadOnlyList<Author> authors,
            IReadOnlyList<Picture?> covers,
            IReadOnlyList<Picture> pictures)
        {
            _authorCount = authorCount;
            _albumCount = albumCount;
            _pictureCount = pictureCount;
            _authors = authors;
            _covers = covers;
            _pictures = pictures;
        }

        /// <summary>Количество авторов.</summary>
        public long AuthorCount
        {
            get { return _authorCount; }
        }

        /// <summary>Количество альбомов.</summary>
        public long AlbumCount
        {
            get { return _albumCount; }
        }

        /// <summary>Количество рисунков.</summary>
        public long PictureCount
        {
            get { return _pictureCount; }
        }

        /// <summary>Последние авторы.</summary>
        public IReadOnlyList<Author> Authors
        {
            get { return _authors; }
        }

        /// <summary>Первые рисунки альбомов или null для пустых альбомов.</summary>
        public IReadOnlyList<Picture?> Covers
        {
            get { return _covers; }
        }

        /// <summary>Новые рисунки для колоды.</summary>
        public IReadOnlyList<Picture> Pictures
        {
            get { return _pictures; }
        }

        /// <summary>Подбирает форму существительного для счётчика.</summary>
        /// <param name="count">Количество записей.</param>
        /// <param name="one">Форма для единицы.</param>
        /// <param name="few">Форма для двух, трёх и четырёх.</param>
        /// <param name="many">Форма для остальных значений.</param>
        /// <returns>Число и согласованное с ним слово.</returns>
        public static string CountLabel(long count, string one, string few, string many)
        {
            long lastTwo = count % 100;
            long last = count % 10;
            string word = many;
            if (lastTwo < 11 || lastTwo > 14)
            {
                if (last == 1)
                {
                    word = one;
                }
                else if (last >= 2 && last <= 4)
                {
                    word = few;
                }
            }

            return $"{count} {word}";
        }
    }
}
