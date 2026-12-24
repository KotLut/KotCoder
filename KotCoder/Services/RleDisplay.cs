using System.Text;

namespace KotCoder.Services
{
    /// <summary>Защищает переносы строк RLE от преобразования браузером при отправке формы.</summary>
    public static class RleDisplay
    {
        /// <summary>Предел с учётом дополнительной обратной косой черты в каждой группе.</summary>
        public const int MaxLength = RleCodec.MaxEncodedLength + RleCodec.MaxLength;

        /// <summary>Делает служебные символы видимыми в поле RLE.</summary>
        /// <param name="data">Строка RLE из кодировщика.</param>
        /// <returns>Однострочное представление для копирования.</returns>
        public static string Format(string data)
        {
            return data.Replace("\\", "\\\\")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }

        /// <summary>Снимает экранирование поля RLE перед декодированием.</summary>
        /// <param name="text">Значение поля RLE.</param>
        /// <returns>Строка для кодека или null при неверном экранировании.</returns>
        public static string? Parse(string text)
        {
            if (text.Length > MaxLength)
            {
                return null;
            }

            StringBuilder data = new StringBuilder();
            int index = 0;
            for (index = 0; index < text.Length; index++)
            {
                if (text[index] != '\\')
                {
                    data.Append(text[index]);
                    continue;
                }

                index++;
                if (index == text.Length)
                {
                    return null;
                }

                switch (text[index])
                {
                    case '\\':
                        data.Append('\\');
                        break;
                    case 'r':
                        data.Append('\r');
                        break;
                    case 'n':
                        data.Append('\n');
                        break;
                    case 't':
                        data.Append('\t');
                        break;
                    default:
                        return null;
                }
            }

            return data.ToString();
        }
    }
}
