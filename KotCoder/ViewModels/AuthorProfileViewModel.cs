using KotCoder.Models;

namespace KotCoder.ViewModels
{
    /// <summary>Содержимое страницы автора.</summary>
    public sealed class AuthorProfileViewModel
    {
        /// <summary>Собирает профиль автора.</summary>
        /// <param name="author">Автор профиля.</param>
        /// <param name="albums">Альбомы автора.</param>
        /// <param name="pictures">Рисунки из альбомов без повторов.</param>
        public AuthorProfileViewModel(Author author, IReadOnlyList<Album> albums, IReadOnlyList<Picture> pictures)
        {
            Author = author;
            Albums = albums;
            Pictures = pictures;
        }

        /// <summary>Автор профиля.</summary>
        public Author Author { get; }

        /// <summary>Альбомы автора.</summary>
        public IReadOnlyList<Album> Albums { get; }

        /// <summary>Рисунки в альбомах.</summary>
        public IReadOnlyList<Picture> Pictures { get; }
    }
}
