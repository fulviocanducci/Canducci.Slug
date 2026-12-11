using System;
using System.Globalization;
using System.Text;

namespace Canducci.Slug
{
    internal static class SlugUtils
    {
        internal static string GenerateSlug(string phrase, int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            }

            if (string.IsNullOrWhiteSpace(phrase))
            {
                return string.Empty;
            }

            string normalized = RemoveAccent(phrase);
            normalized = ReplaceSeparators(normalized);

            if (length > 0 && normalized.Length > length)
            {
                normalized = TruncateAtWordBoundary(normalized, length);
            }

            return normalized;
        }

        private static string RemoveAccent(string phrase)
        {
            string transliterated = phrase
                .Replace("Æ", "Ae")
                .Replace("æ", "ae")
                .Replace("Œ", "Oe")
                .Replace("œ", "oe")
                .Replace("ẞ", "Ss")
                .Replace("ß", "ss")
                .Replace("Ð", "D")
                .Replace("ð", "d")
                .Replace("Þ", "Th")
                .Replace("þ", "th")
                .Replace("Ł", "L")
                .Replace("ł", "l")
                .Replace("Ø", "O")
                .Replace("ø", "o")
                .Replace("Đ", "D")
                .Replace("đ", "d")
                .Replace("Ŧ", "T")
                .Replace("ŧ", "t")
                .Replace("Ŋ", "Ng")
                .Replace("ŋ", "ng")
                .Replace("ı", "i")
                .Replace("Ƶ", "Z")
                .Replace("ƶ", "z")
                .ToLowerInvariant()
                .Normalize(NormalizationForm.FormD);

            StringBuilder result = new StringBuilder(transliterated.Length);

            foreach (char character in transliterated)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(character);
                if (category == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (category == UnicodeCategory.UppercaseLetter ||
                    category == UnicodeCategory.LowercaseLetter ||
                    category == UnicodeCategory.TitlecaseLetter ||
                    category == UnicodeCategory.ModifierLetter ||
                    category == UnicodeCategory.OtherLetter ||
                    category == UnicodeCategory.DecimalDigitNumber)
                {
                    result.Append(char.ToLowerInvariant(character));
                }
                else
                {
                    result.Append('-');
                }
            }

            return result.ToString();
        }

        private static string ReplaceSeparators(string text)
        {
            StringBuilder result = new StringBuilder(text.Length);
            bool lastWasSeparator = true;

            foreach (char character in text)
            {
                if (character == '-')
                {
                    if (!lastWasSeparator)
                    {
                        result.Append('-');
                        lastWasSeparator = true;
                    }
                }
                else
                {
                    result.Append(character);
                    lastWasSeparator = false;
                }
            }

            if (result.Length > 0 && result[result.Length - 1] == '-')
            {
                result.Length--;
            }

            return result.ToString();
        }

        private static string TruncateAtWordBoundary(string slug, int length)
        {
            StringBuilder result = new StringBuilder(length);

            foreach (string word in slug.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int nextLength = result.Length == 0
                    ? word.Length
                    : result.Length + 1 + word.Length;

                if (nextLength > length)
                {
                    break;
                }

                if (result.Length > 0)
                {
                    result.Append('-');
                }

                result.Append(word);
            }

            if (result.Length == 0)
            {
                result.Append(slug, 0, Math.Min(length, slug.Length));
                while (result.Length > 0 && result[result.Length - 1] == '-')
                {
                    result.Length--;
                }
            }

            return result.ToString();
        }
    }
}
