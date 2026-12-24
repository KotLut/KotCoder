using KotCoder.Models;

namespace KotCoder.ViewModels
{
    /// <summary>Содержимое выбранного альбома.</summary>
    public sealed class AlbumContentsViewModel
    {
        private readonly Album _album;
        private readonly IReadOnlyList<AlbumPicture> _items;

        /// <summary>Инициализирует объект AlbumContentsViewModel.</summary>
        /// <param name="album">Выбранный альбом.</param>
        /// <param name="items">Рисунки в порядке показа.</param>
        public AlbumContentsViewModel(Album album,
            IReadOnlyList<AlbumPicture> items)
        {
            _album = album;
            _items = items;
        }

        /// <summary>Выбранный альбом.</summary>
        public Album Album
        {
            get { return _album; }
        }

        /// <summary>Рисунки в порядке показа.</summary>
        public IReadOnlyList<AlbumPicture> Items
        {
            get { return _items; }
        }
    }
}
