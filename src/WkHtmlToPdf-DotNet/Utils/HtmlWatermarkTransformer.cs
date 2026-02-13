using System;

namespace WkHtmlToPdfDotNet
{
    internal static class HtmlWatermarkTransformer
    {
        public static string ApplyHeaderStamp(string html, string text)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return html;
            }

            string watermarkText = string.IsNullOrWhiteSpace(text) ? "order not payed" : text;

            string safeText = watermarkText
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");

            const string css = @"
<style id=""wkhtml-watermark-header-stamp"">
@media print {
  .wkhtml-watermark-header-stamp-host {
    position: relative;
    overflow: hidden;
  }

  .wkhtml-watermark-header-stamp {
    position: absolute;
    top: 50%;
    left: 0;
    width: 100%;
    text-align: center;
    transform: translateY(-50%) rotate(-16deg);
    transform-origin: center center;
    pointer-events: none;
    z-index: 2000;
  }

  .wkhtml-watermark-header-stamp span {
    display: inline-block;
    font-family: Arial, sans-serif;
    font-size: 78px;
    font-weight: 800;
    letter-spacing: 2px;
    line-height: 1.05;
    text-transform: uppercase;
    color: rgba(168, 0, 0, 0.2);
    border: 6px solid rgba(168, 0, 0, 0.24);
    padding: 12px 28px;
    white-space: nowrap;
    max-width: 94%;
    box-sizing: border-box;
  }
}
</style>
";

            string withCss = HtmlStringReplaceUtility.InsertBefore(html, "</head>", css);

            string replacement = "<div class=\"header wkhtml-watermark-header-stamp-host\"><div class=\"wkhtml-watermark-header-stamp\"><span>"
                + safeText
                + "</span></div>";

            return HtmlStringReplaceUtility.ReplaceAllIgnoreCase(withCss, "<div class=\"header\">", replacement);
        }
    }
}
