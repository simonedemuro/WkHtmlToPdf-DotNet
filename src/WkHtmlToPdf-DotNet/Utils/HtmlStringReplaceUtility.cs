using System;
using System.Text;

namespace WkHtmlToPdfDotNet
{
    internal static class HtmlStringReplaceUtility
    {
        public static string InsertBefore(string html, string marker, string insertion)
        {
            if (string.IsNullOrEmpty(html) || string.IsNullOrEmpty(marker) || string.IsNullOrEmpty(insertion))
            {
                return html;
            }

            int markerIndex = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex < 0)
            {
                return html + insertion;
            }

            return html.Substring(0, markerIndex) + insertion + html.Substring(markerIndex);
        }

        public static string ReplaceAllIgnoreCase(string html, string searchText, string replacement)
        {
            if (string.IsNullOrEmpty(html) || string.IsNullOrEmpty(searchText) || replacement == null)
            {
                return html;
            }

            int currentIndex = 0;
            int matchIndex = html.IndexOf(searchText, StringComparison.OrdinalIgnoreCase);

            if (matchIndex < 0)
            {
                return html;
            }

            var builder = new StringBuilder(html.Length + (replacement.Length * 3));

            while (matchIndex >= 0)
            {
                builder.Append(html, currentIndex, matchIndex - currentIndex);
                builder.Append(replacement);

                currentIndex = matchIndex + searchText.Length;
                matchIndex = html.IndexOf(searchText, currentIndex, StringComparison.OrdinalIgnoreCase);
            }

            builder.Append(html, currentIndex, html.Length - currentIndex);

            return builder.ToString();
        }
    }
}
