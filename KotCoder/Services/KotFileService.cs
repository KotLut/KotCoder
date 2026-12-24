using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using KotCoder.Models;

namespace KotCoder.Services
{
    /// <summary>Сериализует и проверяет подарочные альбомы KotCoder.</summary>
    public static class KotFileService
    {
        /// <summary>Версия формата, которую поддерживает приложение.</summary>
        public const int Version = 1;

        /// <summary>Максимальный размер файла в байтах.</summary>
        public const int MaxBytes = 5 * 1024 * 1024;

        /// <summary>Максимальное число рисунков в подарке.</summary>
        public const int MaxPictures = 100;

        private const int MaxTotalLength = 1000000;

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
            MaxDepth = 5,
            AllowDuplicateProperties = false,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true
        };

        /// <summary>Создаёт файл UTF-8, который можно импортировать обратно.</summary>
        /// <param name="album">Копия альбома.</param>
        /// <returns>Содержимое файла .kot.</returns>
        /// <exception cref="InvalidDataException">Альбом нарушает ограничения формата.</exception>
        public static byte[] Export(KotAlbum album)
        {
            Validate(album);
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(album, Options);
            if (data.Length > MaxBytes)
            {
                throw new InvalidDataException("Файл больше 5 МиБ. Сократите альбом.");
            }

            return data;
        }

        /// <summary>Читает файл и проверяет его до обращения к базе.</summary>
        /// <param name="stream">Поток выбранного файла.</param>
        /// <returns>Проверенная копия альбома.</returns>
        /// <exception cref="InvalidDataException">Неверная структура, версия или содержимое файла.</exception>
        public static KotAlbum Import(Stream stream)
        {
            KotAlbum? album = null;
            try
            {
                album = JsonSerializer.Deserialize<KotAlbum>(stream, Options);
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException("Неверная структура .kot. Выберите файл, экспортированный из KotCoder.", exception);
            }

            if (album == null)
            {
                throw new InvalidDataException("В файле нет альбома.");
            }

            Validate(album);
            return album;
        }

        /// <summary>Проверяет метаданные, цвета и все рисунки до сохранения.</summary>
        /// <param name="album">Содержимое файла.</param>
        /// <exception cref="InvalidDataException">В альбоме обнаружены неверные данные.</exception>
        private static void Validate(KotAlbum album)
        {
            if (album.Version != Version)
            {
                throw new InvalidDataException($"Версия {album.Version} не поддерживается. Нужна версия {Version}.");
            }

            CheckName(album.Title, 150, "Название альбома");
            CheckName(album.Author, 100, "Имя автора");
            CheckText(album.Description, 2000, "Описание альбома");
            CheckText(album.AuthorDescription, 1000, "Описание автора");
            if (album.CreatedAt == default || album.CreatedAt.Offset != TimeSpan.Zero)
            {
                throw new InvalidDataException("Неверная дата создания. Ожидается время UTC.");
            }

            if (album.Pictures.Length > MaxPictures)
            {
                throw new InvalidDataException($"В одном файле допускается до {MaxPictures} рисунков.");
            }

            int position = 0;
            int totalLength = 0;
            string? art = null;
            foreach (KotPicture picture in album.Pictures)
            {
                position++;
                if (picture == null)
                {
                    throw new InvalidDataException($"Рисунок №{position} отсутствует.");
                }

                CheckName(picture.Title, 150, $"Название рисунка №{position}");
                CheckText(picture.Caption, 500, $"Подпись №{position}");
                if (!Regex.IsMatch(picture.Color, @"\A#[0-9A-Fa-f]{6}\z"))
                {
                    throw new InvalidDataException($"У рисунка №{position} неверный цвет.");
                }

                art = RleCodec.Decode(picture.EncodedData);
                if (string.IsNullOrWhiteSpace(art) || art.Contains('\0'))
                {
                    throw new InvalidDataException($"Рисунок №{position} пуст или содержит ошибку RLE.");
                }

                totalLength += art.Length;
                if (totalLength > MaxTotalLength)
                {
                    throw new InvalidDataException("Общая длина рисунков превышает 1 000 000 единиц UTF-16.");
                }
            }
        }

        /// <summary>Проверяет однострочное обязательное поле.</summary>
        /// <param name="value">Значение.</param>
        /// <param name="limit">Допустимая длина.</param>
        /// <param name="label">Название поля.</param>
        /// <exception cref="InvalidDataException">Поле пустое или содержит недопустимые символы.</exception>
        private static void CheckName(string value, int limit, string label)
        {
            CheckText(value, limit, label);
            if (string.IsNullOrWhiteSpace(value) || value.Contains('\r') || value.Contains('\n'))
            {
                throw new InvalidDataException($"{label} должно занимать одну непустую строку.");
            }
        }

        /// <summary>Проверяет длину текста и отсутствие нулевых символов.</summary>
        /// <param name="value">Текст.</param>
        /// <param name="limit">Допустимая длина.</param>
        /// <param name="label">Название поля.</param>
        /// <exception cref="InvalidDataException">Нарушены ограничения текстового поля.</exception>
        private static void CheckText(string? value, int limit, string label)
        {
            if (value != null && (value.Length > limit || value.Contains('\0')))
            {
                throw new InvalidDataException($"{label} содержит нулевой символ или превышает лимит {limit}.");
            }
        }
    }
}
