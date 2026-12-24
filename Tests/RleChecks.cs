using KotCoder.Services;

namespace KotCoder.Tests
{
    /// <summary>Проверяет RLE независимо от веб-сервера и базы данных.</summary>
    internal static class RleChecks
    {
        private static int _passed = 0;

        /// <summary>Запускает примеры, проверки границ и обратимости.</summary>
        public static void Main()
        {
            Check(RleCodec.Encode("***77") == "3:*2:7", "Формат с цифрами");
            Check(RleCodec.Encode(new string(':', 12)) == "12::", "Двоеточие");
            Check(RleCodec.Encode("🐈🐈") == "2:🐈", "Символ из двух единиц UTF-16");
            Check(RleCodec.ReadGroups("5:*3:_2:/").SequenceEqual(new[] { "*****", "___", "//" }),
                "Последовательность групп");
            Check(RleDisplay.Format("1:\\1:\r1:\n1:\t") == @"1:\\1:\r1:\n1:\t", "Экранирование");
            Check(RleDisplay.Parse(@"1:\x") == null, "Неизвестный управляющий символ");
            Check(RleDisplay.Parse("1:\\") == null, "Незавершённое экранирование");

            string[] samples = { "", " ", "   \t", " \r\n\r\n  ", "\n\n🐈\n", "\\n\\r\\t", "  #7:/\\\"()  ",
                new string('*', RleCodec.MaxLength), string.Concat(Enumerable.Repeat("\\\t", 50000)) };
            foreach (string sample in samples)
            {
                RoundTrip(sample);
            }

            string[] errors = { ":", "0:*", "01:a", "1:", "-2:#", "2", "1:a3:", "1\0:x",
                "a:b", "1:\uD800", "100001:*", "50001:🐈", "100000:x1:a", "2147483648:x", "+1:a" };
            string? message = null;
            foreach (string invalid in errors)
            {
                Check(RleCodec.Decode(invalid, out message) == null && !string.IsNullOrEmpty(message),
                    "Отклонение строки " + invalid);
            }

            bool rejected = false;
            try
            {
                RleCodec.Encode(new string('x', RleCodec.MaxLength + 1));
            }
            catch (ArgumentException)
            {
                rejected = true;
            }

            Check(rejected, "Проверка лимита исходного текста");
            Random random = new Random(42);
            const string Alphabet = "abc :77#\\/\r\n\t";
            int size = 0;
            for (size = 0; size < 500; size++)
            {
                RoundTrip(new string(Enumerable.Range(0, size)
                    .Select(index => Alphabet[random.Next(Alphabet.Length)]).ToArray()));
            }

            Console.WriteLine($"Успешных проверок RLE — {_passed}");
        }

        /// <summary>Проверяет оба пути восстановления текста с точностью до символа.</summary>
        /// <param name="text">Исходная строка.</param>
        private static void RoundTrip(string text)
        {
            string encoded = RleCodec.Encode(text);
            Check(RleCodec.Decode(encoded) == text, $"Декодирование строки длиной {text.Length}");
            Check(RleDisplay.Parse(RleDisplay.Format(encoded)) == encoded,
                $"Передача через текстовое поле для строки длиной {text.Length}");
        }

        /// <summary>Останавливает проверку при первом расхождении.</summary>
        /// <param name="success">Результат сравнения.</param>
        /// <param name="name">Проверяемое условие.</param>
        /// <exception cref="InvalidOperationException">Условие не выполнено.</exception>
        private static void Check(bool success, string name)
        {
            if (!success)
            {
                throw new InvalidOperationException(name);
            }

            _passed++;
        }
    }
}
