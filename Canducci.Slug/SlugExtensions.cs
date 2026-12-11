namespace Canducci.Slug
{
    /// <summary>
    /// Slug Extensions class String
    /// </summary>
    public static class SlugExtensions
    {
        /// <summary>
        /// Generates a URL-safe slug from text.
        /// </summary>
        /// <param name="phrase">Text to convert.</param>
        /// <returns>The normalized slug, or an empty string for null or empty text.</returns>
        public static string ToSlug(this string phrase)
        {
            return SlugUtils.GenerateSlug(phrase, 0);
        }

        /// <summary>
        /// Generates a URL-safe slug with a maximum length.
        /// </summary>
        /// <param name="phrase">Text to convert.</param>
        /// <param name="length">Maximum length. Use zero for no limit.</param>
        /// <returns>The normalized slug, or an empty string for null or empty text.</returns>
        public static string ToSlug(this string phrase, int length)
        {
            return SlugUtils.GenerateSlug(phrase, length);
        }
    }
}
