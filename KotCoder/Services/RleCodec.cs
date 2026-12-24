using System.Globalization;
using System.Text;

namespace KotCoder.Services
{
    /// <summary>Кодирует группы одинаковых символов в формате «количество:символ».</summary>
    public static class RleCodec
    {
        /// <summary>Максимальная длина распакованного рисунка в единицах UTF-16.</summary>
        public const int MaxLength = 100000;

        /// <summary>Максимальная длина RLE, если каждый символ образует свою группу.</summary>
        public const int MaxEncodedLength = MaxLength * 3;

        /// <summary>Кодирует рисунок без изменения пробелов и переносов строк.</summary>
        /// <param name="text">Исходный текст.</param>
        /// <returns>Последовательность групп RLE.</returns>
        /// <exception cref="ArgumentException">Текст слишком длинный или содержит некорректный Unicode.</exception>
        public static string Encode(string text)
        {
            if (text.Length > MaxLength)
            {
                throw new ArgumentException("Слишком большой рисунок.", nameof(text));
            }

            StringBuilder result = new StringBuilder();
            int start = 0;
            int end = 0;
            Rune symbol = default;
            while (start < text.Length)
            {
                symbol = Rune.GetRuneAt(text, start);
                end = start + symbol.Utf16SequenceLength;
                while (end < text.Length && Rune.GetRuneAt(text, end) == symbol)
                {
                    end += symbol.Utf16SequenceLength;
                }

                result.Append((end - start) / symbol.Utf16SequenceLength);
                result.Append(':');
                result.Append(text, start, symbol.Utf16SequenceLength);
                start = end;
            }

            return result.ToString();
        }

        /// <summary>Восстанавливает рисунок для библиотеки и альбомов.</summary>
        /// <param name="data">Строка RLE.</param>
        /// <returns>Исходный текст или null при повреждении данных.</returns>
        public static string? Decode(string data)
        {
            return Decode(data, out _);
        }

        /// <summary>Проверяет все группы и возвращает только полный результат.</summary>
        /// <param name="data">Строка RLE.</param>
        /// <param name="error">Причина ошибки или null при успехе.</param>
        /// <returns>Восстановленный рисунок или null.</returns>
        public static string? Decode(string data, out string? error)
        {
            error = null;
            StringBuilder result = new StringBuilder();
            try
            {
                foreach (string group in ReadGroups(data))
                {
                    result.Append(group);
                }

                return result.ToString();
            }
            catch (FormatException exception)
            {
                error = exception.Message;
                return null;
            }
        }

        /// <summary>Последовательно восстанавливает группы для показа рисунка.</summary>
        /// <param name="data">Строка RLE.</param>
        /// <returns>Каждая группа содержит все повторы одного символа.</returns>
        /// <exception cref="FormatException">При чтении нарушен формат или превышен лимит.</exception>
        public static IEnumerable<string> ReadGroups(string data)
        {
            if (data.Length > MaxEncodedLength)
            {
                throw new FormatException("Слишком длинная строка RLE.");
            }

            int index = 0;
            int separator = 0;
            int count = 0;
            int length = 0;
            int remaining = MaxLength;
            Rune symbol = default;
            while (index < data.Length)
            {
                separator = data.IndexOf(':', index);
                if (separator <= index || data[index] == '0'
                    || !int.TryParse(data.AsSpan(index, separator - index), NumberStyles.None,
                        CultureInfo.InvariantCulture, out count)
                    || count <= 0 || data.AsSpan(index, separator - index).Contains('\0'))
                {
                    throw new FormatException($"С позиции {index + 1} ожидается положительное число без ведущих нулей и двоеточие.");
                }

                if (separator + 1 >= data.Length || !Rune.TryGetRuneAt(data, separator + 1, out symbol))
                {
                    throw new FormatException($"После двоеточия на позиции {separator + 1} нужен символ.");
                }

                if (count > remaining / symbol.Utf16SequenceLength)
                {
                    throw new FormatException("После декодирования получится больше 100 000 единиц UTF-16.");
                }

                length = count * symbol.Utf16SequenceLength;
                remaining -= length;
                if (symbol.IsBmp)
                {
                    yield return new string((char)symbol.Value, count);
                }
                else
                {
                    yield return string.Concat(Enumerable.Repeat(symbol.ToString(), count));
                }

                index = separator + 1 + symbol.Utf16SequenceLength;
            }
        }
    }
}
